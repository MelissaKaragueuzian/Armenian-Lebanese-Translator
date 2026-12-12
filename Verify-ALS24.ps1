param([switch]$Capture, [string]$BuildFolder = 'bin\Debug')
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Windows.Forms,System.Drawing,System.Design
$project = Join-Path $PSScriptRoot 'ArmenianLebaneseTranslator'
$bin = Join-Path $project $BuildFolder
[void][Reflection.Assembly]::LoadFrom((Join-Path $bin 'Newtonsoft.Json.dll'))
$assembly = [Reflection.Assembly]::LoadFrom((Join-Path $bin 'ArmenianLebaneseTranslator.exe'))
$scratch = Join-Path $PSScriptRoot ('Verification-' + [Guid]::NewGuid().ToString('N'))
[void](New-Item -ItemType Directory $scratch)
$screens = Join-Path $PSScriptRoot 'Screenshots'
$flags = [Reflection.BindingFlags]'Instance,NonPublic'
function Kind([string]$name) { $assembly.GetTypes() | Where-Object Name -eq $name | Select-Object -First 1 }
function Make([string]$name, [object[]]$values = @()) {
    $type = Kind $name
    $ctor = $type.GetConstructors([Reflection.BindingFlags]'Instance,Public,NonPublic') |
        Where-Object { $_.GetParameters().Count -eq $values.Length } | Select-Object -First 1
    $ctor.Invoke($values)
}
function Check($condition, [string]$description) {
    if (!$condition) { throw "FAIL $description" }
    Write-Host "PASS $description"
}
function C($form, [string]$name) {
    $control = $form.Controls.Find($name, $true) | Select-Object -First 1
    if (!$control) { throw "Control missing: $name" }
    $control
}
function Click($form, [string]$name) {
    $button = C $form $name
    if (!$button.Visible -or !$button.Enabled) { throw "Control unavailable: $name" }
    $button.PerformClick()
    [Windows.Forms.Application]::DoEvents()
}
function Wait-Until($predicate) {
    $watch = [Diagnostics.Stopwatch]::StartNew()
    while (!(& $predicate) -and $watch.Elapsed.TotalSeconds -lt 55) {
        [Windows.Forms.Application]::DoEvents()
        Start-Sleep -Milliseconds 60
    }
    if (!(& $predicate)) { throw 'Timed out waiting for form operation' }
}
function Shot($form, [string]$name) {
    if (!$Capture) { return }
    [void](New-Item -Path $screens -ItemType Directory -Force)
    $form.Refresh()
    [Windows.Forms.Application]::DoEvents()
    $bitmap = New-Object Drawing.Bitmap($form.Width, $form.Height)
    try {
        $form.DrawToBitmap($bitmap, (New-Object Drawing.Rectangle(0,0,$form.Width,$form.Height)))
        $bitmap.Save((Join-Path $screens ($name + '.png')), [Drawing.Imaging.ImageFormat]::Png)
    } finally { $bitmap.Dispose() }
}
function Shown($form) {
    $form.Show()
    [Windows.Forms.Application]::DoEvents()
}
function Use-Modal($owner,[string]$button,[string]$formName,[scriptblock]$body) {
    $probe = New-Object Windows.Forms.Timer
    $probe.Interval = 100
    $result = @{ Hit = $false; Error = $null }
    $handler = {
        $modal = [Windows.Forms.Application]::OpenForms | Where-Object Name -eq $formName | Select-Object -First 1
        if (!$modal) { return }
        $probe.Stop()
        try {
            if ($owner.Visible -or @([Windows.Forms.Application]::OpenForms | Where-Object Visible).Count -ne 1) {
                throw "Expected only $formName to be visible"
            }
            & $body $modal
            $result.Hit = $true
        }
        catch { $result.Error = $_ }
        finally { if (!$modal.IsDisposed) { $modal.Close() } }
    }.GetNewClosure()
    # Keep helper function lookup in the script scope for the callback.
    $event = [EventHandler]$handler
    $probe.add_Tick($event)
    try { $probe.Start(); Click $owner $button }
    finally { $probe.Dispose() }
    if ($result.Error) { throw $result.Error }
    Check $result.Hit "$($owner.Name) opens $formName"
    Check $owner.Visible "$($owner.Name) is visible again after Back"
}

[Windows.Forms.Application]::EnableVisualStyles()
[Windows.Forms.Application]::SetCompatibleTextRenderingDefault($false)
try {
    $legacy = Join-Path $scratch 'Users.csv'
    [IO.File]::WriteAllLines($legacy, [string[]]@('FirstName,LastName,Email,Password',
        'Test,Legacy,legacy@example.test,Legacy-pass'))
    $store = Make 'ProfileStore' @([string]$scratch,[string]$legacy)
    $store.MigrateLegacy()
    Check (!(Test-Path -LiteralPath $legacy)) 'Legacy credential file replaced after migration'
    Check ($null -ne $store.SignIn('LEGACY@example.test','Legacy-pass')) 'Case-insensitive migrated sign-in'

    $login = Make 'Login_Form' @($store)
    Shown $login
    Shot $login '01-Login'
    Click $login 'btnSignIn'
    Check ((C $login 'status').Text -like '*both*') 'Login empty-field feedback'
    (C $login 'showPassword').Checked = $true
    Check (!(C $login 'txbPassword').UseSystemPasswordChar) 'Show password'
    (C $login 'showPassword').Checked = $false
    Check ((C $login 'txbPassword').UseSystemPasswordChar) 'Hide password'
    Use-Modal $login 'btnSignUp' 'Sign_up_Forms' { param($form) $form.Controls.Find('btnBack',$true)[0].PerformClick() }

    $signup = Make 'Sign_up_Forms' @($store)
    Shown $signup
    Shot $signup '02-Sign-up'
    Click $signup 'btnSignUp'
    Check ((C $signup 'status').Text -like '*four fields*') 'Registration required fields'
    (C $signup 'txbFirstName').Text = 'Demo'
    (C $signup 'txbLastName').Text = 'Learner'
    (C $signup 'txbEmail').Text = 'bad'
    (C $signup 'txbPassword').Text = 'Demo-pass-24'
    Click $signup 'btnSignUp'
    Check ((C $signup 'status').Text -like '*valid email*') 'Registration email validation'
    (C $signup 'txbEmail').Text = 'learner@example.test'
    Click $signup 'btnSignUp'
    Wait-Until { $null -ne $store.Find('learner@example.test') -and (C $signup 'btnSignUp').Enabled }
    $profile = $store.Find('learner@example.test')
    Check ($signup.DialogResult -eq 'OK') 'Registration writes a profile'
    $signup.Dispose()
    $duplicate = Make 'Sign_up_Forms' @($store)
    Shown $duplicate
    (C $duplicate 'txbFirstName').Text='Duplicate'
    (C $duplicate 'txbLastName').Text='Learner'
    (C $duplicate 'txbEmail').Text='LEARNER@example.test'
    (C $duplicate 'txbPassword').Text='Different-pass'
    Click $duplicate 'btnSignUp'
    Wait-Until { (C $duplicate 'btnSignUp').Enabled }
    Check ((C $duplicate 'status').Text -like '*already*') 'Duplicate-account feedback'
    Click $duplicate 'btnBack'
    $duplicate.Dispose()

    (C $login 'txbEmail').Text='learner@example.test'
    (C $login 'txbPassword').Text='bad'
    Click $login 'btnSignIn'
    Wait-Until { (C $login 'btnSignIn').Enabled }
    Check ((C $login 'status').Text -like '*do not match*') 'Incorrect credentials'
    (C $login 'txbPassword').Text='Demo-pass-24'
    $choiceTimer = New-Object Windows.Forms.Timer
    $choiceTimer.Interval = 120
    $choiceTest = @{ Hit = $false }
    $choiceTimer.add_Tick({
        $openChoice = [Windows.Forms.Application]::OpenForms | Where-Object Name -eq 'Choice_Form' | Select-Object -First 1
        if (!$openChoice) { return }
        $choiceTimer.Stop()
        $choiceTest.Hit = !$login.Visible -and (C $openChoice 'welcome').Text -like '*Demo Learner*'
        Click $openChoice 'logout'
    })
    $choiceTimer.Start()
    Click $login 'btnSignIn'
    Wait-Until { $choiceTest.Hit -and (C $login 'status').Text -like '*signed out*' }
    Check ((C $login 'txbPassword').Text.Length -eq 0) 'Login opens Choice and logout returns to the password field cleared'
    $choiceTimer.Dispose()
    $login.Dispose()

    $choice = Make 'Choice_Form' @($store,$profile)
    Shown $choice
    Shot $choice '03-Choose-a-mode'
    Use-Modal $choice 'btnTranslateMode' 'Translator_Form' { param($form) $form.Controls.Find('btnBack',$true)[0].PerformClick() }
    Use-Modal $choice 'btnLearningMode' 'Learning_Form' { param($form) $form.Controls.Find('btnBack',$true)[0].PerformClick() }
    $choice.Dispose()
    $book = Kind 'Phrasebook'
    $look = $book.GetMethod('Lookup')
    $items = $book.GetField('Entries').GetValue($null)
    $sample = $items[0]
    $translator = Make 'Translator_Form' @($store,$profile)
    Shown $translator
    Click $translator 'btnTranslate'
    Check ((C $translator 'status').Text -like '*Enter a word*') 'Translator empty input'
    (C $translator 'txbSourceLanguage').Text=$sample[1]
    Click $translator 'btnTranslate'
    Check ((C $translator 'txbTargetLanguage').Text -ceq $sample[2]) 'Offline word translation'
    Check ((C $translator 'txbTargetLanguage').RightToLeft -eq 'Yes') 'Arabic output is RTL'
    Click $translator 'btnCopy'
    Click $translator 'btnFavorite'
    Check ($profile.History.Count -eq 1 -and $profile.Favorites.Count -eq 1) 'History and favorite recorded'
    Use-Modal $translator 'btnHistory' 'TranslationHistory_Form' { param($form) $form.Controls.Find('back',$true)[0].PerformClick() }
    Use-Modal $translator 'btnFavorites' 'TranslationHistory_Form' { param($form) $form.Controls.Find('back',$true)[0].PerformClick() }
    (C $translator 'txbSourceLanguage').SelectionLength = 0
    Shot $translator '04-Translate'
    $translator.Width += 109
    [Windows.Forms.Application]::DoEvents()
    $width1 = (C $translator 'txbSourceLanguage').Width
    $width2 = (C $translator 'txbTargetLanguage').Width
    Check ([Math]::Abs($width1-$width2) -le 2) 'Two equal columns after resize'
    foreach ($index in @(1,16)) {
        (C $translator 'txbSourceLanguage').Text=$items[$index][1]
        Click $translator 'btnTranslate'
        Check ((C $translator 'txbTargetLanguage').Text -ceq $items[$index][2]) "Offline phrase or sentence at index $index"
    }
    (C $translator 'cmbTargetLanguage').SelectedIndex=0
    (C $translator 'txbSourceLanguage').Text=$sample[2]
    Click $translator 'btnTranslate'
    Check ((C $translator 'txbTargetLanguage').Text -ceq $sample[1] -and (C $translator 'txbSourceLanguage').RightToLeft -eq 'Yes') 'Reverse lookup and RTL source'
    Click $translator 'btnClear'
    Check ((C $translator 'txbSourceLanguage').Text -eq '' -and (C $translator 'txbTargetLanguage').Text -eq '') 'Clear both editors'
    (C $translator 'txbSourceLanguage').Text='unavailable sample'
    Click $translator 'btnTranslate'
    Check ((C $translator 'status').Text -like 'No offline entry*') 'Unknown phrase explains offline limits'
    (C $translator 'online').Checked=$true
    Click $translator 'btnTranslate'
    Wait-Until { (C $translator 'btnTranslate').Enabled }
    Write-Host ('Online test: ' + (C $translator 'status').Text)
    $translator.Dispose()

    $history = Make 'TranslationHistory_Form' @($store,$profile,$false)
    Shown $history
    Shot $history '05-History'
    (C $history 'search').Text=$sample[1]
    $list = C $history 'entries'
    Check ($list.Items.Count -eq 2) 'History search matches source or target'
    $list.Items[0].Selected = $true
    Click $history 'copy'
    Click $history 'delete'
    Check ($list.Items.Count -eq 1 -and $profile.Favorites.Count -eq 1) 'Delete history entry without deleting favorite'
    $list.Items[0].Selected = $true
    Click $history 'open'
    Check ($history.DialogResult -eq 'OK') 'Reopen history entry'
    $history.Dispose()

    $learn = Make 'Learning_Form' @($store,$profile)
    Shown $learn
    $category = C $learn 'category'
    $activity = C $learn 'activity'
    Check (($category.Items -join ', ') -ceq 'Colors, Days, Months, Seasons') 'Only the four original categories appear'
    Use-Modal $learn 'btnColor' 'Color_Form' { param($form) $form.Controls.Find('btnBack',$true)[0].PerformClick() }
    Use-Modal $learn 'btnDay_Month_Season' 'Day_Months_Season_Form' { param($form) $form.Controls.Find('btnBack',$true)[0].PerformClick() }
    $type = Kind 'Learning_Form'
    $currentField = $type.GetField('current',$flags)
    for ($i=0; $i -lt $category.Items.Count; $i++) {
        $category.SelectedIndex=$i
        Click $learn 'retry'
        $entry = $currentField.GetValue($learn)
        $answer = (0..3 | ForEach-Object { C $learn "answer$_" } | Where-Object Text -CEQ $entry[2] | Select-Object -First 1)
        Click $learn $answer.Name
        Check ($entry[0] -ceq $category.Text -and (C $learn 'feedback').Text -like 'Correct!*') ("Correct answer in " + $category.Text)
    }
    $category.SelectedIndex=0
    $displayedField = $type.GetField('displayed',$flags)
    for ($q=0; $q -lt 5; $q++) {
        $target = $currentField.GetValue($learn)[2]
        $button = (0..3 | ForEach-Object { C $learn "answer$_" } | Where-Object Text -CEQ $target | Select-Object -First 1)
        Click $learn $button.Name
        if ($q -eq 0) { Shot $learn '06-Learning-quiz' }
        if ($q -lt 4) { Click $learn 'next' }
    }
    Check ($profile.Points -eq 90 -and $profile.CompletedLessons -eq 1 -and (C $learn 'progress').Value -eq 5) 'Five-question lesson, XP and completion'
    Click $learn 'retry'
    Check ((C $learn 'progress').Value -eq 0) 'Retry resets the current lesson'
    $activity.SelectedIndex=1
    Shot $learn '07-Matching'
    $displayed = $displayedField.GetValue($learn)
    foreach ($idx in @(0,2,4)) {
        Click $learn "answer$idx"
        $match = @(1,3,5) | Where-Object {[object]::ReferenceEquals($displayed[$idx],$displayed[$_])} | Select-Object -First 1
        Click $learn "answer$match"
    }
    Check ((C $learn 'next').Enabled -and $profile.Points -eq 120) 'Matching three pairs'
    $activity.SelectedIndex=2
    Click $learn 'answer0'
    Shot $learn '08-Flashcard'
    Click $learn 'answer2'
    Check ((C $learn 'next').Enabled) 'Flashcard reveal and self-check'
    $activity.SelectedIndex=3
    Check ((C $learn 'swatch').BorderStyle -eq 'FixedSingle' -and (C $learn 'prompt').Text -eq 'Name this color') 'Color recognition swatch'
    Shot $learn '09-Color-recognition'
    $activity.SelectedIndex=4
    (C $learn 'typedAnswer').Text='wrong'
    Click $learn 'checkAnswer'
    Check ((C $learn 'feedback').Text -like 'Answer:*') 'Typed translation shows the expected answer'
    Shot $learn '10-Translation-challenge'
    $learn.Dispose()

    $ref = Make 'Color_Form'
    Shown $ref
    Click $ref 'btnOrangeTranslate'
    Check ((C $ref 'lblOranges').Text -ceq $look.Invoke($null,@((C $ref 'lblOrange').Text,$true))) 'Original color reference and illustration'
    Shot $ref '11-Color-reference'
    Click $ref 'btnBack'
    $ref.Dispose()
    $calendar = Make 'Day_Months_Season_Form'
    Shown $calendar
    Click $calendar 'btnMondayTranslate'
    Check ((C $calendar 'lblMondays').Text -ceq $look.Invoke($null,@((C $calendar 'lblMonday').Text,$true))) 'Days reference reveals the original vocabulary'
    (C $calendar 'sections').SelectedIndex = 1
    Click $calendar 'btnJanuaryTranslate'
    Check ((C $calendar 'lblJanuarys').Text -ceq $look.Invoke($null,@((C $calendar 'lblJanuary').Text,$true))) 'Original calendar reference and illustrations'
    Shot $calendar '12-Calendar-reference'
    (C $calendar 'sections').SelectedIndex = 2
    Click $calendar 'btnWinterTranslate'
    Check ((C $calendar 'lblWinters').Text -ceq $look.Invoke($null,@((C $calendar 'lblWinter').Text,$true))) 'Seasons reference reveals the original vocabulary'
    $calendar.Dispose()

    $reopened = Make 'ProfileStore' @([string]$scratch,[string]$legacy)
    $saved = $reopened.Find('learner@example.test')
    Check ($saved.Points -eq 130 -and $saved.CompletedLessons -eq 1 -and $saved.History.Count -ge 3 -and $saved.Favorites.Count -eq 1) 'History, favorites and progress persist after reload'
    Check (!(Get-Content -Raw (Join-Path $scratch 'Profiles.json')).Contains('Demo-pass-24')) 'Stored profile excludes plaintext password'

    foreach ($name in 'Login_Form','Sign_up_Forms','Choice_Form','Translator_Form','Learning_Form','TranslationHistory_Form','Color_Form','Day_Months_Season_Form') {
        $type = Kind $name
        $surface = New-Object ComponentModel.Design.DesignSurface
        try {
            $surface.BeginLoad($type)
            Check ($surface.IsLoaded -and $surface.LoadErrors.Count -eq 0) "WinForms DesignSurface can load $name"
        } finally { $surface.Dispose() }
    }
} finally {
    foreach ($form in @([Windows.Forms.Application]::OpenForms)) { $form.Dispose() }
    $resolved = (Resolve-Path -LiteralPath $scratch).ProviderPath
    if ($resolved -eq $scratch -and (Split-Path $resolved) -eq $PSScriptRoot -and
        -not (Get-ChildItem -LiteralPath $scratch -Recurse -Force -Attributes ReparsePoint)) {
        Remove-Item -LiteralPath $resolved -Recurse -Force
    }
}

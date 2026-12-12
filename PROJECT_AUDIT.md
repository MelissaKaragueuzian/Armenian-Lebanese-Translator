# ALS24 project audit

## July 2024 baseline

The original assignment listed Armenian-to-Lebanese translation, voice, learning, history, offline use, and profiles. The original source was a .NET Framework 4.8 WinForms solution. It included Siticone 2.1.1 and Newtonsoft.Json 13.0.3, CSV sign-in, navigation that opened new forms and hid existing ones, and image-based references for colors and the calendar. The translator and reference handlers made synchronous MyMemory requests. History was held in memory. A previous update added a second runtime-built interface, so the original forms shown by Visual Studio did not match the startup flow.

## Requirements verification

| Original requirement | Status | Evidence |
| --- | --- | --- |
| Armenian-to-Lebanese text translation | Partially implemented | Offline Armenian and Lebanese Arabic words, phrases, and bundled full sentences passed in both directions. Arabic editor direction was checked. MyMemory returned unavailable during the live preview test, so free-form translation remains unverified. Online Arabic may be Modern Standard Arabic and is labeled as a preview. |
| Armenian voice input and Lebanese voice output | Removed | The previous voice path lacked a compatible recognizer and usable output in the test environment. No speech buttons or speech dependencies remain. |
| Language learning with quizzes and flashcards | Fully implemented and tested | Colors, Days, Months, and Seasons, the five activity types, feedback, five-question lessons, XP, progress, and retry were exercised. The original color and calendar forms still reveal Armenian vocabulary offline. |
| Translation history | Fully implemented and tested | History persisted after reload. Search matched both languages. Open, copy, and delete were exercised. Deleting history preserves independently saved favorites. |
| Offline translation | Fully implemented and tested for bundled entries | The dictionary returned local words, phrases, and bundled sentences in both directions. Unknown phrases displayed the offline limit. The offline path requires no API. |
| User profiles, favorites and progress | Fully implemented and tested | Registration, invalid and duplicate credentials, password visibility, sign-in, logout, history, favorites, preferences, XP, and completed lessons were exercised. The July 2024 account records migrated to salted hashes. |

Calendar vocabulary was checked against a Lebanese Arabic teaching reference, and traditional orthography and selected Armenian letter names were cross-checked against teaching references. This starter set still benefits from review by speakers familiar with regional variants. [Lebanese calendar vocabulary](https://languagewave.com/2020/02/06/episode-11-months-and-seasons-of-the-year/) · [Traditional Armenian orthography](https://www.columbia.edu/cu/mesaas/languages/armenian/) · [Western Armenian letter names](https://ru.wikipedia.org/wiki/%D0%97%D0%B0%D0%BF%D0%B0%D0%B4%D0%BD%D0%BE%D0%B0%D1%80%D0%BC%D1%8F%D0%BD%D1%81%D0%BA%D0%B8%D0%B9_%D1%8F%D0%B7%D1%8B%D0%BA)

## Build and interface verification

- Visual Studio Community 2026 **18.10.12224.181** and the .NET Framework **4.8** targeting pack. Debug and Release both built with zero warnings and errors. The Release executable opened the Sign in window.
- The functional test instantiated all eight native forms, exercised the modal navigation and account workflows, and checked equal-width translator columns after resizing. It used synthetic account data in a temporary directory. The [test script](Verify-ALS24.ps1) can be run from Windows PowerShell 5.1 after a Debug build with `powershell.exe -NoProfile -STA -ExecutionPolicy Bypass -File .\Verify-ALS24.ps1`. Add `-Capture` to refresh the runtime screenshots.
- All eight forms loaded through the .NET WinForms `DesignSurface` with zero load errors. The final Choice, Translator and Learning layouts were compared directly in Visual Studio with refreshed runtime screenshots. Direct IDE comparison of the other five forms and higher display scaling remain unverified.
- Navigation tests verified that the current window is the only visible application form during modal transitions and that the parent returns after Back.
- A clean copy of the files selected by Git's ignore rules built and launched. Local profiles, legacy CSV files, Visual Studio caches, and generated binaries were excluded. The publication files were checked for identifiable credential patterns. No remote was configured or pushed.
- Each form has a parameterless constructor for design-time loading. The permanent visual controls and their default properties are in the `.Designer.cs` files. Images resolve from the retained form resources and project assets. Profile storage, translation and lesson logic run through separate runtime constructors or events.
- The active project and form resources have no Siticone references. The Siticone and unused speech packages were removed. Newtonsoft.Json 13.0.3 remains bundled. The successful Release launch migrated seven existing accounts to hashed storage, with two alternate hashes to preserve valid credentials on duplicate legacy accounts. The original plaintext CSV was retired after its replacement was saved.

## Changes and filenames

- **Existing form pairs revised** — `Login_Form`, `Sign_up_Forms`, `Choice_Form`, `Translator_Form`, `Learning_Form`, `LearningCategories/Color_Form`, and `LearningCategories/Day_Months_Season_Form`.
- **History form added** — `Forms/TranslationHistory_Form.cs`, `Forms/TranslationHistory_Form.Designer.cs`, and `Forms/TranslationHistory_Form.resx`. This form also presents favorites.
- **Other source revised** — `Classes/Program.cs`, `Classes/Phrasebook.cs`, `Classes/ProfileStore.cs`, and `ArmenianLebaneseTranslator.csproj`. The original `Users.cs`, `Methods.cs`, and `History.cs` are retained as reference source outside the compilation.
- **Superseded files removed** — `MainForm.cs`, `LearningPanel.cs`, `ProfileDialog.cs`, and `Theme.cs` were added in the previous maintenance pass and replaced by the original form flow.
- **Documentation and verification** — `README.md`, `PROJECT_AUDIT.md`, `PORTFOLIO.md`, `Verify-ALS24.ps1`, and the refreshed `Screenshots/` set.
- **Renames** — The earlier cleanup removed the student identifier from the source folder and solution filenames, renamed `Class` to `Classes`, and renamed `Learning Form Categories` to `LearningCategories`.

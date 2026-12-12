# Armenian-to-Lebanese Translator

**ALS24 · Originally developed in July 2024**

A Windows desktop project for translating common Armenian and Lebanese Arabic words and phrases and practising vocabulary. The Armenian material uses traditional spelling, including **Հայերէն**.

## Run on Windows

1. Build **Release** in Visual Studio as described below. In File Explorer, open `ArmenianLebaneseTranslator\bin\Release` and double-click **ArmenianLebaneseTranslator.exe**. Keep the accompanying DLLs in the same folder.
2. Sign in with an existing local account or select **Create an account**. On first launch with a July 2024 account file, wait for the password migration to finish.
3. Choose **Translate mode** or **Learning mode**. For a quick offline check, translate `Բարեւ` to `مرحبا`.

To build from source, install **Visual Studio Community 2026** with the **.NET desktop development** workload and the **.NET Framework 4.8 Developer Pack**. The version used for this milestone is **18.10.12224.181**. Open [ArmenianLebaneseTranslator.sln](ArmenianLebaneseTranslator/ArmenianLebaneseTranslator.sln), select **Debug** or **Release**, and press **F5**. The executable is under `ArmenianLebaneseTranslator\bin\<Configuration>\`. Running the compiled program requires Windows with the .NET Framework 4.8 runtime or a compatible in-place 4.x update.

To edit a form, right-click its main `.cs` file under **Forms** in Solution Explorer and select **View Designer**. The permanent controls and layout are defined in the paired `.Designer.cs` file.

## Features

- Two-way offline translation for bundled words, phrases, and a small set of complete sentences.
- Optional MyMemory online preview for text outside the phrasebook. Turn it on in the translator when you want to send an unknown phrase to the service.
- Per-account translation history, search, reopen, copy, individual deletion, and favorites.
- Colors, Days, Months, and Seasons lessons with multiple choice, matching, flashcards, color recognition, and typed translation. Exercises include XP, feedback, five-question progress, and retry.
- Original color and calendar reference forms with offline answer reveals.
- Local accounts with salted PBKDF2-SHA256 password hashes. Profiles, preferences, history, and progress live in `ArmenianLebaneseTranslator/Data/Profiles.json` when launched from this source tree. The old CSV credentials migrate after the replacement is saved.

## Project layout and dependencies

| Path | Contents |
| --- | --- |
| `ArmenianLebaneseTranslator/Forms/` | Login, sign-up, mode choice, translator, history, learning, and reference forms |
| `ArmenianLebaneseTranslator/Classes/` | Entry point, phrasebook, local profile storage, and retained July 2024 source |
| `ArmenianLebaneseTranslator/Resources/` | Original images and illustrations |
| `Screenshots/` | Screens from the running Windows application |

C#, native Windows Forms, and .NET Framework 4.8. The pinned Newtonsoft.Json 13.0.3 DLL and its license are included for offline builds. The project needs no database server, API key, or paid service.

## Screenshots

![Blue-and-white mode choice with the original illustrations](Screenshots/03-Choose-a-mode.png)

[Sign in](Screenshots/01-Login.png) · [Sign up](Screenshots/02-Sign-up.png) · [Translate](Screenshots/04-Translate.png) · [History](Screenshots/05-History.png) · [Learning quiz](Screenshots/06-Learning-quiz.png) · [Matching](Screenshots/07-Matching.png) · [Flashcards](Screenshots/08-Flashcard.png) · [Color recognition](Screenshots/09-Color-recognition.png) · [Translation challenge](Screenshots/10-Translation-challenge.png) · [Color reference](Screenshots/11-Color-reference.png) · [Calendar reference](Screenshots/12-Calendar-reference.png)

## Changes since July 2024

The original login, registration, choice, translator, learning, and picture-based reference forms now use native controls and the original blue-and-white visual identity. Local storage supports hashed credentials, saved history and favorites, and lesson progress. The lesson and translator screens use editable Designer layouts with runtime updates for content and interaction state.

## Known limitations

- Offline translation matches bundled entries. Free-form translation depends on MyMemory. The service was unavailable during verification, and its Arabic can be Modern Standard Arabic.
- Voice input and read-aloud were removed because compatible Armenian recognition and Lebanese Arabic playback were unavailable in the test environment.
- Spelling follows traditional Armenian conventions. Regional Lebanese variants and alternate typed answers have limited coverage.

See the [project audit](PROJECT_AUDIT.md) for the six original requirements and test coverage, and [portfolio notes](PORTFOLIO.md) for the presentation copy.

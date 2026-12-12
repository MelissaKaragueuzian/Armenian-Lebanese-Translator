# Portfolio notes · ALS24

## Short description

My first C# project, built in July 2024, is a Windows Forms app for translating common Armenian and Lebanese Arabic expressions and practising vocabulary through short activities.

## Project description

The translator pairs traditional Armenian spelling with a small Lebanese Arabic phrasebook. Its blue-and-white interface separates translation and learning. Users can save favorites, search their translation history, and practise colors, days, months, and seasons through quizzes, matching, flashcards, and typed challenges. The colors lesson includes color recognition. Scores and completed lessons are stored locally by account.

## My original contributions

- Created the July 2024 ALS24 Windows Forms project and its login, sign-up, mode selection, translator, learning menu, and picture-based color and calendar reference screens.
- Established the original blue-and-white layout and included the translation and learning illustrations.
- Connected the original translation flow to a web service and used a local CSV for account records.

The later maintenance pass converted the screens to native Windows Forms controls, restored a Designer-based startup flow, and extended offline translation, account storage, and learning activities.

## Technologies and skills shown

- **Technologies** — C#, Windows Forms, .NET Framework 4.8, Visual Studio, Newtonsoft.Json, and HTTP requests to MyMemory.
- **Skills** — Event-driven desktop programming, Designer layout, form navigation, input validation, Unicode and right-to-left text, local persistence, salted password hashing, and functional testing.
- **Demo** — Start with offline translation, then complete a five-question lesson and show the profile's saved progress. [Runtime screenshots](Screenshots)

## Limits and later work

Offline coverage is limited to the curated phrasebook. The optional online preview may use standard Arabic and could not be verified end to end. Speech is unavailable in this milestone. A later iteration could expand reviewed vocabulary, accept more valid spellings in typed exercises, and evaluate a browser demonstration for the interactive CV.

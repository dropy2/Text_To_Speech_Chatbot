# Changes in this version

## New look and 6 switchable themes

![The new look, Twitch Purple theme](new_gui.png)

The whole interface has been redesigned. Every control and feature is still there and works the same way; only the look and the layout changed. Your saved settings carry over.

### Themes

Pick a theme under **Settings → Appearance → Theme**. The whole program switches instantly, and the choice is saved in `userSettings.json`, so it stays after a restart.

| Theme | Look | Screenshot |
|---|---|---|
| **Twitch Purple** (default) | Twitch's purple menu bar, light pages, Dosis headings | [screenshots/theme-TwitchPurple.png](screenshots/theme-TwitchPurple.png) |
| Midnight | Dark navy with a purple accent, close to the old colours | [screenshots/theme-Midnight.png](screenshots/theme-Midnight.png) |
| Clean Light | Bright white and indigo, minimal | [screenshots/theme-CleanLight.png](screenshots/theme-CleanLight.png) |
| Graphite | Calm dark grey with a teal accent | [screenshots/theme-Graphite.png](screenshots/theme-Graphite.png) |
| Neon | Black with hot pink and cyan | [screenshots/theme-Neon.png](screenshots/theme-Neon.png) |
| WW2 Field Manual | Olive drab, khaki paper, stencil headings and typewriter text | [screenshots/theme-WW2.png](screenshots/theme-WW2.png) |

Each theme is one small file in the `Themes` folder with about 25 colours, two corner sizes and the fonts. `Themes/Styles.xaml` describes how every control looks using those colours, so a new theme only takes a new colour file plus one line in `Classes/Themes.cs`.

### What changed on each page

* **Menu bar:** It now has an app name and a speaker icon on the left and the menu on the right. The page you are on is highlighted, and the item under the mouse lights up. Before, there was only a red hover colour and nothing showed which page was open.
* **Home:**
  * The page has two cards. "Twitch chat" holds the connection and "Playback" holds pause, skip and volume.
  * A status line with a coloured dot says "Not connected", "Connecting to …", "Connected to …" or "Could not connect. Check the internet connection and the Settings page." Before, a failed connect showed nothing.
  * The Connect button turns red while connected, so it is clear it now disconnects. It is greyed out while busy.
  * The pause, skip and skip all lights now show which hotkey each one uses.
  * The volume slider shows the volume in percent.
  * The unused debug text box was removed.
* **Commands:**
  * One table with a header row, a line between rows and every other row lightly shaded. Before, it was five separate columns.
  * Usage is shown in a code font.
  * Long descriptions wrap instead of being cut off.
  * The table fits the window, so there is no sideways scrolling.
* **Settings:**
  * Grouped into cards: Twitch connection, Optional functions, Appearance, Speak messages from, and Hotkeys.
  * Every field has its label on the left and a short hint where useful.
  * The text next to a check box can now be clicked too.
  * Hotkey boxes are read-only and say "Click a box and press the key you want to use". Pressed keys no longer end up as typed text.
  * Keys pressed with Alt are now recorded as the actual key instead of "System".
* **About:** The text sits in one card with the app name and the version as a title.
* **Every page** scrolls when the window is small, and the window now has a minimum size (820 × 480) so the layout can't be squeezed into an unusable shape.
* **All controls are drawn by the app itself.** Buttons, text boxes, check boxes, drop-down lists, the slider and the scroll bars all follow the theme, including in the dark themes, where the Windows default controls would show up as white boxes.

### Bug fixed along the way

* **The Dosis font in the menu was never used.** `Fonts/Dosis.ttf` was in the repository but not included in the program, so Windows silently showed another font. The project now includes everything in `Fonts`.

### New files

* `Themes/*.xaml`: the six themes and the shared control styles.
* `Classes/Themes.cs`: the list of themes and the code that switches them.
* `Fonts/DosisSemiBold.ttf`: a bold cut of the existing Dosis font for the Twitch Purple headings. WPF can't pick a weight from the original variable font, so the headings came out very thin.
* `Fonts/BlackOpsOne.ttf`: the stencil font for the WW2 theme, under the SIL Open Font License (see `Fonts/BlackOpsOne-OFL.txt`). Its internal family name was changed to `BlackOpsOne` because WPF did not find it under the name with spaces.
* `new_gui.png` and `screenshots/`: the pictures above.

### Measured

| | Before the new look | With the new look |
|---|---|---|
| Startup (folder build, under Wine) | about 1.9 s | about 1.9 s, no measurable change |
| Memory after startup | 296 to 311 MB | 300 MB, no measurable change |
| Program size | 157.8 MB | 158.2 MB (+0.4 MB, the two fonts) |
| Build warnings | 0 | 0 |
| Bug checks from below | 10 of 10 | 10 of 10 |

Tested under Wine by clicking through the real app:
* All 6 themes were opened on all 4 pages.
* Switching theme from the drop-down list changes the whole window at once and is saved.
* Unticking "Admin" saves `adminSpeaks: false`.
* Pressing F9 in the pause box saves the new key and shows it on Home.
* Connect with no internet shows the red "Could not connect" status.

The screenshots were taken under Wine with stand-in fonts for Segoe UI and Courier New, so text looks slightly different on Windows.

---

## Earlier in this version: bug fixes and speed-ups

This version fixes bugs, uses fewer resources and cleans up the code. It is still C# with WPF on .NET 8.

This first round left the user interface exactly as it was. Every page (Home, Commands, Settings, About) was screenshotted in the old and the new version and compared pixel by pixel. There were 0 differing pixels on every page, both for the folder build and for the single `.exe` file. The new look above came afterwards.

The built-in Twitch key in `Settings.cs` is unchanged.

Saved data from the old version is kept. The new version reads the existing files in the `data` folder (`userSettings.json`, `commandFile.json`, `twitchUserData.json`) without any conversion, and the saved, encrypted OAuth key still works.

---

## Results at a glance

All numbers are from the old and new versions built from source on the same machine. How they were measured is described at the end.

| What was measured | Old version | New version | Change |
|---|---|---|---|
| Bug checks passed (10 checks, see below) | 1 of 10 | 10 of 10 | 9 bugs fixed |
| Press **Connect** with no internet | Unhandled exception (on Windows the app closes) | Button goes back to "Connect", app keeps running | Crash fixed |
| A badly written `!regex` pattern on a 35 character message | Speech stuck for good (still stuck after 8 s) | Pattern skipped after 0.25 s | No more hang |
| Startup, single `.exe` (time until the window appears) | 1.53 s | 1.10 s | **About 28% faster** |
| Startup, folder build | 1.46 s | 1.13 s | **About 23% faster** |
| Size of the single `.exe` | 168.6 MB | 151.3 MB | **10% smaller (-17.2 MB)** |
| Size of the folder build | 174.6 MB, 305 files | 157.8 MB, 281 files | **10% smaller, 24 fewer files** |
| Threads still running after a failed Connect | 24 | 18 | 6 leftover threads fewer |
| Applying 30 word and 30 regex substitutions to a message | 336 µs, 114,632 bytes of garbage | 10.0 µs, 864 bytes | **34x faster, 133x less garbage** |
| Checking a chat message for commands | 5.0 µs, 1,216 bytes | 0.52 µs, 224 bytes | **About 10x faster, 5x less garbage** |
| Looking up a viewer's alias and voice (2,000 saved viewers) | 62 µs, 240 bytes | 0.14 µs, 0 bytes | **About 450x faster, no garbage** |
| How evenly viewers are spread over 4 voices | 96.0% / 0.6% / 2.9% / 0.6% | 24.7% / 25.0% / 25.1% / 25.2% | Voices actually differ now |
| Build warnings | 91 | 0 | All fixed |
| Lines of C# | 3,427 | 1,938 | 43% less code for the same features |

Memory use at startup is about the same, 322 to 326 MB in both versions. Wine adds a lot to that number, so it is not a good measure of the real figure on Windows. The memory saving that does show up is in the work done for every chat message: the garbage column in the table above.

---

## Bug fixes

### Crashes and freezes

1. **Connect crashed the app when Twitch could not be reached.**
   *Before:* With no internet, or with Twitch down, pressing Connect threw an exception that nothing caught. The library only catches one type of error, and the one it actually throws (`AggregateException`) slipped past it to the app. On Windows that closes the program.
   *Now:* Any error while connecting is caught. The button just stays on "Connect" and you can try again.
   *Measured:* The old version logged `Unhandled exception. System.AggregateException ... Host not found`. The new version stayed running with no errors.

2. **The window froze while connecting and disconnecting.**
   *Before:* Connecting ran on the UI thread and can take up to 10 seconds per attempt, so the window stopped responding until it was done. Disconnecting also ran on the UI thread.
   *Now:* Both run in the background and the window stays responsive. A second click while it is still busy is ignored, so you can no longer start two connections at once.

3. **One bad message could stop text to speech for good.**
   *Before:* Chat commands and speech ran on one thread, and an error inside a command (for example a bot reply while the channel was not joined yet, or an empty message) ended that thread. Nothing was spoken after that until the program was restarted, and nothing told you why.
   *Now:* Each message is handled on its own. If one fails it is skipped and the next one is spoken as normal.
   *Measured:* The old speech thread died on an empty message. The new one spoke the next message.

4. **A bad `!regex` pattern could hang speech forever.**
   *Before:* Some patterns, for example `(a+)+$`, take exponentially long on certain messages. One such chat message stopped all speech permanently and kept one CPU core at 100%.
   *Now:* Every substitution pattern gets 250 ms. If it takes longer it is skipped for that message.
   *Measured:* Old version still stuck after 8 seconds. New version moved on after 0.25 seconds.

5. **An invalid `!regex` pattern was accepted.**
   *Before:* A pattern that is not a valid regular expression was saved, the bot replied that it would be used, and from then on it failed silently on every message.
   *Now:* The pattern is checked first and the bot replies "... is not a valid regex pattern."

6. **The Settings page could crash after moving to another PC.**
   *Before:* Windows encrypts the saved OAuth key so that only the same Windows user on the same PC can read it. After copying the `data` folder to another PC or user account, reading it threw an error when the Settings page opened and when connecting.
   *Now:* If the saved key can't be decrypted, the built-in key is used and you can type a new one in Settings.

7. **Pausing and then closing the program.**
   *Before:* The speech thread could keep the process alive after the window closed, for example when speech was paused in the middle of a message.
   *Now:* Speech is resumed and stopped properly when closing, and the speech thread can no longer keep the process running.

### Saved data

8. **A damaged save file was replaced with an empty one.**
   *Before:* If a file in `data` couldn't be read (for example after a crash during saving), the program saved the defaults over it. All aliases, voices and ignored users in `twitchUserData.json`, or all your command settings, were gone.
   *Now:* The damaged file is kept as `[name].corrupt` before the defaults are used, so it can be recovered.

9. **Files could be left half written.**
   *Before:* Files were written in place, so a crash or power cut at the wrong moment left a broken file, which then led to point 8.
   *Now:* Each file is written to a temporary file first and then swapped in, so a save either completes or leaves the old file untouched.

10. **Ignored words and substitutions were lost on every update.**
    *Before:* An earlier change moved the saved files into the `data` folder, but `ignoredWords.json` and `substitutionWords.json` were missed. They were still saved next to the program files. In the single `.exe` that is a hidden temporary folder (`%TEMP%\.net\...`) which changes with every new version, so these lists started empty after each update and could be wiped by temp cleanup.
    *Now:* They are saved in the `data` folder with the other files. On first start the new version looks for them in the old place and copies them over automatically.
    *Measured:* In testing, the new version found and imported the `substitutionWords.json` left behind by the old version.

### Chat commands

11. **Substitutions for symbols never worked.** The README's own example, `!substitute <3 wub`, did nothing.
    *Before:* Words were matched with `\b` (word boundary) on both sides, and there is no word boundary next to symbols like `<`, so `<3`, `:)` or `c++` could never match.
    *Now:* A boundary is only required on a side that starts or ends with a letter or digit.
    *Measured:* "i <3 you" with `<3` set to "love". Old: "i <3 you". New: "i love you".

12. **A substitution could not be changed.**
    *Before:* Running `!substitute brb back` and then `!substitute brb return` failed silently on the second one, but the bot still replied that it would be used.
    *Now:* The new substitute replaces the old one.
    *Measured:* Old version still said "back". New version says "return".

13. **`!removesubstitute` said it worked when it didn't.**
    *Before:* Words containing symbols such as `c++` could not be removed, and the bot replied "has been removed" whether anything was removed or not.
    *Now:* The word is found correctly, and the bot says "Could not remove ..." when the word isn't on the list.

14. **A double space could mute the whole chat.**
    *Before:* `!ignoreword  spam` (two spaces) added an empty word, and every message "contains" an empty word, so nothing was spoken any more.
    *Now:* Extra spaces are ignored in all commands, and empty words can't be added.
    *Measured:* After that command, the old version muted "hello". The new version didn't.

15. **Ignored words only matched exact capitals.** `!ignoreword http` did not catch "HTTP://..." or "Http".
    *Now:* Ignored words match in upper or lower case.

16. **`!ignore @name` didn't work.** Twitch puts an `@` in front of a name when you pick it from the list, and the bot saved "@troll" instead of "troll".
    *Now:* A leading `@` is removed in `!ignore`, `!unignore`, `!useralias` and `!uservoice`.

17. **The admin wasn't recognised if their name had capitals.**
    *Before:* The chat name was compared in lower case against the name exactly as typed in Settings. "BossMan" in Settings never matched, so admin-only commands such as `!closetts` didn't work for them.
    *Now:* Names are compared without regard to capitals.
    *Measured:* With "BossMan" in Settings, old: STREAMER. New: ADMIN.

18. **`!uservoice` always replied with the usage text as well.** Even after a successful change the bot sent "Correct usage in the form of ...". It now only does that when the command is used wrongly.

19. **A missing voice made a viewer go silent.** If someone had picked a voice that was later uninstalled, their messages failed and were never spoken. They now get an installed voice instead.

20. **Some viewer names were never spoken.** The calculation that picks a default voice from the viewer's name could throw an error for some names (1 in 20,000 random names in testing). Those viewers' messages were silently dropped. This is fixed by the change in "Voices" below.

21. **Bot replies longer than 500 characters were dropped.** Twitch refuses longer messages, so for example `!voices` with many voices installed sent nothing. Replies are now cut to 500 characters.

22. **`!closetts` closed without cleaning up.** It ended the process at once, so the "Closing TTS TwitchBot." message never reached the chat and the keyboard hook was not removed. It now closes the window normally, which disconnects properly first.

23. **Disconnect and close messages often never reached the chat.** The connection was closed straight after the goodbye message was queued, which threw it away. The bot now waits up to a second for it to be sent.

24. **Commands waited behind the speech queue.**
    *Before:* A moderator's `!ignore troll` was only handled after every message before it had been spoken, troll's spam included.
    *Now:* Commands take effect the moment they arrive, and ignored users and words also apply to messages that are already waiting.

### Hotkeys

25. **Holding the pause key toggled pause on and off repeatedly.** Windows repeats a held key many times a second. Only the first press now counts.

26. **The key-up check was wrong.** Because of an operator precedence mistake, the check for a valid key event was applied to the wrong messages, and the key-up event was only raised when the key-down event had a listener. Both are fixed.

27. **Hotkeys could stop working.** The pause, skip and skip all work ran inside the Windows keyboard hook. Every key press on the whole PC waits for that hook, and Windows silently removes a hook that is too slow. The hook now only hands the work over to the program and returns at once.

### Thread safety

28. **The message queue wasn't safe to use from several threads.** New messages arrive on the Twitch thread, are spoken on the speech thread, and "skip all" clears them from the UI thread, all on a plain `Queue` that is not made for that. This could corrupt the queue or throw. It is now a `BlockingCollection`, which is made for it. Commands and the speech thread also share a lock for the user, word and substitution lists.

---

## Using fewer resources

### Faster startup (about 28%)

* **Kick isn't loaded any more.** The Kick connection is switched off in the UI, but the old version still created it at startup, which loads the Kick libraries (including Puppeteer and Pusher). It is now only created if a Kick message ever arrives.
* **No unused Twitch connection at startup.** The old version built a full Twitch client and WebSocket connection in the constructor and then threw them away on the first Connect.
* **Pages are created when first opened.** The Commands, Settings and About pages used to be built at startup. They are now built the first time you click them.
* **Smaller dependencies.** The project used the `TwitchLib` 3.3.0 bundle, which pulls in the Twitch API, PubSub, Helix and V5 libraries. Only the chat client is used, so it now references `TwitchLib.Client` 3.2.4, the same chat client version the bundle already used. `Newtonsoft.Json` is now referenced directly at the same version (13.0.3) instead of coming in indirectly.

### Less work for every chat message

* **Substitutions are built once.** The old version rebuilt the combined word pattern and parsed every regex pattern from scratch for every message, and printed several debug lines per pattern. The patterns are now built once and only rebuilt after a `!substitute` or `!regex` change. Measured: 34 times faster, 133 times less garbage.
* **Command lookup doesn't copy anything.** The old version copied the whole command table for every message, scanned it up to five times, and called commands through `DynamicInvoke` (slow reflection). The new version scans the list once and calls the command directly. Measured: about 10 times faster.
* **Viewer lookup is instant.** Saved viewers are kept in a dictionary keyed by name and platform instead of a list that was searched twice per message, lower-casing every name on the way. Measured: from 62 µs to 0.14 µs with 2,000 saved viewers.
* **The voice list is read once.** The old version asked Windows for the list of installed voices for every message spoken. It also created a new `SpeechSynthesizer` for every `!voice`, `!uservoice` and `!voices` command and never disposed of it, so each use leaked one. The list is now read once and reused.
* **No more console output.** The old code wrote several debug lines to the console for every message. The app has no console window, so this was pure waste.
* **Random pick without sorting.** Picking a random substitute used to shuffle the whole list by sorting it on new GUIDs. It now picks one random index.

### Less work while idle

* **The speech thread sleeps until there is a message.** It used to wake up 10 times a second, all day long, to check an empty queue. It now waits on the queue and uses no CPU until a message arrives. (Under Wine both versions showed the same idle CPU, because Wine's own background work is much larger than this.)
* **Old connections are closed for good.** Every Connect used to create a new connection without closing the old one. Each leftover connection kept a library task that checks the connection state 5 times a second, for as long as the program ran. Old connections are now disposed. Measured: 24 threads after a failed Connect before, 18 now.
* **The settings file isn't rewritten for nothing.** The volume slider saved `userSettings.json` on every value change, including when the page loaded. It now only saves when the volume actually changes.
* **No disk round trip for command changes.** The Commands page used a second copy of the command list, so every change was saved to disk and then loaded back from disk into the copy the bot uses. There is now one shared list, so the change takes effect at once. It is still saved, as before.

### Smaller download (10%)

* Dropping the unused Twitch libraries (see above).
* `SatelliteResourceLanguages=en`: the app is English only, so the translated WPF system messages for 13 languages are no longer included.
* `ConcurrentGarbageCollection=false`: the app makes very little garbage, so the background garbage collector thread isn't needed.

The single `.exe` still unpacks to a temporary folder on first start (`IncludeAllContentForSelfExtract` is unchanged). Without that setting the `.exe` failed to start in testing.

I also tried ReadyToRun (precompiling to native code). It made startup about 0.1 s faster again, but the `.exe` grew by 29 MB and used about 47 MB more memory, so it was left out.

---

## Other visible behaviour changes

* **Default voices are now spread evenly.** Viewers who haven't picked a voice with `!voice` get one based on their name. The old calculation multiplied all the letters together, which nearly always ended in a number divisible by every voice count, so almost everyone got the first voice (96% in testing with 4 voices). It now uses a proper hash (FNV-1a), so each voice gets about a quarter of the viewers. **Viewers without a chosen voice will hear a different voice than before.** Voices picked with `!voice` or `!uservoice` are not affected.
* **Ignored words now match any capitals** (bug 15).
* **Commands take effect at once**, not after the queued messages have been spoken (bug 24).
* **Reply wording:** "vaild" is corrected to "valid", and "useage" to "usage". A new reply says when an alias contains no allowed characters, and another says when a regex pattern is invalid.
* **A `#` typed in front of the channel name** in Settings is now removed.

---

## Code clean-up

* **One place for loading and saving** (`Classes/DataFile.cs`). The five near-identical blocks of file code in `ChatUserManager`, `CommandsManager`, `IgnoredWords`, `SettingsManager` and `SubstitutionWords` are replaced by one helper that also does the safe saving and backups described above.
* **No more global property bag.** Objects were passed around through `Application.Current.Properties["..."]` and cast back each time. They are now passed in constructors, so the compiler can check them.
* **One `CommandsManager`.** The old code created two (see "No disk round trip" above).
* **The seven `SetX` commands share code.** The repeated "find the user, remove them, change them, add them back" blocks are replaced by `GetOrAdd`, `ChangeAlias`, `ChangeVoice` and `SetIgnored`.
* **The Commands page** builds each row in one small method and no longer wraps every cell in an extra `Grid` (75 fewer UI elements, same look).
* **The Settings page** sets up its check boxes from one table, instead of a list plus a double loop on every click.
* **The hotkey and window code** in `MainWindow.xaml.cs` lost its duplicate `using` lines and repeated try/catch blocks.
* **Dead code removed:** the unused whisper and new subscriber handlers in `TwitchBot` (with the "my_friend" sample text), the unused `ProcessChatMessage`, `AddCommand`, `ToggleCommand`, `ModifyCommand`, `ContainsAny`, `FormatByteArrayAsString`, `Reverse` and `ToString` methods, the unused `MyTextBox`, `MyLabel` and `MyComboBox` classes, the unused `paused` field, and many unused `using` lines.
* **Errors are no longer swallowed silently.** Empty `catch { }` blocks now at least write the error to the debug output.
* **All 91 compiler warnings are fixed**, mostly nullable reference warnings. These point at places where a missing value can crash the program, so fixing them also fixed real problems, for example the Kick badge list and old save files that lack a value.
* **The `Commands` class** is still saved in the same format, but loading it now only takes the parts you can change (command text, privilege, enabled). Usage and description always come from the program, so improved descriptions in a new version actually show up.

---

## How this was tested

The app needs Windows, so it was built from source with the .NET 8 SDK (8.0.428) and run under Wine 9.0 (a Windows compatibility layer for Linux) with a virtual screen.

* **UI:** Each page was opened by clicking the menu and screenshotted in both versions. The screenshots were compared with ImageMagick: 0 differing pixels on every page.
* **Bug checks:** A small test program was built against each version's own DLL and ran the same chat messages and commands through both. Results:

| Check | Old | New |
|---|---|---|
| Empty message leaves speech running | No | Yes |
| Admin name with capitals recognised | No (STREAMER) | Yes (ADMIN) |
| `<3` substituted | No | Yes |
| Substitution can be changed | No | Yes |
| Ignored word matches other capitals | No | Yes |
| Double space in `!ignoreword` mutes everything | Yes | No |
| `!ignore @Name` works | No | Yes |
| Bad regex on a 35 character message | Stuck over 8 s | 0.25 s |
| Viewer names that crash the voice picker | 1 in 20,000 | 0 |
| Voice spread over 4 voices | 96 / 0.6 / 2.9 / 0.6% | 24.7 / 25.0 / 25.1 / 25.2% |

* **Speed:** Each operation was run thousands of times after a warm-up, and the best of 5 rounds was kept. Garbage is the memory allocated per call.
* **Startup:** Time from launch until the main window exists, repeated 3 to 4 times per version, taking turns.
* **Connect:** Pressed with no internet access. Then the process was checked for still running, and its threads were counted.

**Not tested here:** a live Twitch connection and real speech through the speakers. The test machine has no internet access to Twitch and no Windows voices. The Twitch library and its version are the same as before, and the speech code uses the same `System.Speech` calls as before. Still, please do one quick check on Windows: connect, send a few chat messages, and try `!voice`, `!substitute`, pause, skip and skip all.

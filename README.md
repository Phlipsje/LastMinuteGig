Forked from original LastMinuteGig project by Ermis Chalkiadakis.

The project has been updated to Unity 6 (version 6000.3.10f1 to be exact).
The game is made for mobile. To view it correctly when playing, click on the 'Free aspect' dropdown at the top-middle of the editor and click the '+' icon to add a custom resolution, then add: Width 1080, Height 1920, to get the mobile-oriented view.

The main scene of interest is 'SustainedProtocol', which holds the main game loop.

In the 'Scripts' folder (which holds all the code), we have a few subdivisions: Audio, Gameplay, Music, Screens, Visuals:
- Audio is for actually playing audio, it has no effect on gameplay.
- Gameplay reads the player's button presses, and then compares them to the music to give results related to it.
- Music contains the music that is generated and played by the player. A 'MusicClip' is one sound that is played. A 'ClipSet' and 'MusicClipSet' are one section of the song (with the same tempo, rhythm, etc). 'GenericMusicClipProvider' is the class that generates MusicClipSets.
- Screens are the different managers of each scene (so they do the control flow within a section of the game).
- Visuals are all visual only, and have no effect on gameplay.

There is a data collection system built in with a network connection. However, the server is not running anymore so the connection fails and the data is stored on the local device as a backup.

There is a 'D2Test' scene (alongside a set of scripts) which seems to not be relevant anymore, it has been left in however, unchanged, in the case we need anything from it.

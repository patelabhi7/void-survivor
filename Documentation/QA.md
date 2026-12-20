# Unity acceptance checklist
Do these in order. Note device, Unity version, and first console error if any.

- [ ] Unity Hub opens the extracted folder without a missing-project error.
- [ ] Console contains no red compilation errors.
- [ ] Play opens branded home page and shows both character portraits and maps.
- [ ] Deploy Ranger / Lab. WASD and arrows move, enemies appear, auto-fire hits.
- [ ] Collect green XP gems until 3 upgrade cards appear; choose and resume.
- [ ] Escape pauses and resume continues same elapsed time.
- [ ] End run once; record score, kills and gold; returning to base shows reward.
- [ ] Deploy Shadow / Wasteland. Melee hits at close range.
- [ ] Earn at least 25 gold, buy permanent upgrade, restart game and verify save.
- [ ] Try Settings: music, effects, FPS and mute.
- [ ] Survive 5 minutes; confirm boss warning, boss HP and dodgeable telegraphs.
- [ ] Survive full run if time permits; verify 20-minute end and unique reward.
- [ ] Web build only after editor tests: keyboard, mobile joystick, audio unlock,
  resize, loading and persistence. Check FPS on target hardware.

Static checks performed in delivery environment: C# source review, scene GUID,
asset names, package manifest JSON, archive integrity. Unity Editor execution and
compilation require a local installed Unity editor and are NOT verified here.
The GUI is immediate-mode and may allocate strings when drawing, so a strict
zero-allocation guarantee and stable 60 FPS are not claimed.

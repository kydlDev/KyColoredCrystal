# KyColoredCrystal - test coverage (spec 12)

Every requirement, and where it is tested. **Automated** = covered by an automated test that ran green; **Manual** = needs a person
(`KyColoredCrystal-Manual` suite or the release checklist); **Gap** = not covered yet. Never mark an untested behaviour as covered.
Update this file with every feature and every new test.

| Feature / requirement | Unit | Integration | TestLab | Manual | Status |
|---|---|---|---|---|---|
| Loads with its exact KydlCore, no errors | - | ManifestTests, ArchitectureRulesTests | startup-clean | - | Automated |
| KY hub page (F6): registered, tabs, opens / closes | - | - | hub-page | hub-look (theme, real keys) | Automated + Manual |
| Feature switches live (Enable Mod / Enable), no stale tabs | KydlCore.Core FeatureRegistry | - | feature-toggle | - | Automated |
| Player config layout (Enable Mod, DebugLog, ranges) | - | SettingsTests | (configOverrides) | - | Automated |
| Harmony patch targets still exist in the game | - | PatchTargetsTests | - | - | Automated |
| Own walls and arch fillers: sizes, support, icons, KY-Items | ArchFillerRulesTests, CrystalPieceRulesTests | - | pieces, visual-arch-fillers | - | Automated |
| KY Brush: paint, tint, copy, icon | BrushPaintRulesTests, BrushRulesTests, CrystalLookRulesTests | - | brush-item, brush-paint, brush-tint, visual-brush | - | Automated |
| Mouse-1 needs a saved colour, Mouse-3 menu for one piece, one click paints once | BrushPaintRulesTests | - | brush-menus, textures | - | Automated |
| Eight textures | PatternRulesTests | - | textures | looks approved by the user 2026-12-22 | Automated |
| Glow on / off per piece | PatternRulesTests | - | glow | looks approved by the user 2026-12-22 | Automated |
| Set copy | SetRulesTests, SetGridPropertyTests | - | set-copy, visual-sets | outline and preview look approved by the user 2026-12-22 | Automated |
| Gamepad combos | - | SettingsTests (every key has one, all different) | gamepad (simulated presses) | a real controller | Automated + Manual |
| Enable switches | - | SettingsTests | config-switches | - | Automated |
| Stacking to 16 m | SupportRulesTests | - | stack-height | - | Automated |
| Refund, free crafting | PaidCostRulesTests | - | refund | - | Automated |
| Rules hold for any input: stored look, tint, set copy, refund, strength | RulePropertyTests (FsCheck) | - | - | - | Automated |
| Speed of the mod's own calculations at the biggest allowed size | Benchmarks (`_quality/benchmarks.md`), SetGridPropertyTests | - | - | - | Automated (measured by hand) |
| Config texts | - | - | config-text | - | Automated |
| Persistence (relog) | CrystalLookRulesTests (stored text) | - | brush-paint, textures | - | Automated |
| KY-Items contributions | CrystalPieceRulesTests, ArchFillerRulesTests | - | pieces, brush-item | - | Automated |
| Preview button in F6 (design shown for 6 s, not saved) | - | - | - | look at it in game | Gap |
| Players without the mod join (T-012) | - | - | - | the user tests it himself | Gap |
| Non-admin: no Admin tab, paint lock | BrushPaintRulesTests (rule only) | - | - | real 2-player test | Gap |
| FPS with a large glowing / textured building (drawing, not in the benchmarks) | - | - | - | - | Gap |

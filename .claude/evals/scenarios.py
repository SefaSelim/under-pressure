"""Behavioural eval scenarios: one per agent and per skill.

Each scenario: prompt (a realistic crewout task), must = list of check groups (each group = regex alternatives, one
must match, case-insensitive), must_not = regexes that signal a wrong project assumption. Score = passed / total.
Answers are written by the agent under test to <results>/<kind>-<name>.md and graded by grade.py.
"""

GLOBAL_MUST_NOT = [r"\bNetworkVariable\b", r"\[ServerRpc\]", r"\bPhoton\b(?! .{0,20}not)", r"\bPUN2?\b"]

A = {}  # agents
S = {}  # skills


def a(name, prompt, must, must_not=()):
    A[name] = dict(prompt=prompt, must=must, must_not=list(must_not))


def s(name, prompt, must, must_not=()):
    S[name] = dict(prompt=prompt, must=must, must_not=list(must_not))


INDEX = [r"kg\.py|project index|project-index"]
WORKLOG = [r"WORKLOG"]
GDD = [r"MAIN_GDD"]
NA = [r"NOT ASSESSED"]
MIRROR = [r"Mirror"]
CMD = [r"\[Command|Command\b"]
SYNC = [r"SyncVar|Sync(List|Dictionary)|SyncCollection"]
LATE = [r"late[- ]?join"]
DISC = [r"disconnect"]

# ------------------------------------------------------------------ agents
a("accessibility-specialist", "In crewout item rarity is shown only by the colour of the plate behind an item icon. A colour-blind tester cannot tell rarities apart. What exactly do you change and where?",
  [[r"RarityPlate"], [r"second channel|shape|star|icon|pattern|label|text"], [r"XAG|Xbox Accessibility|accessibility guideline|Game Accessibility Guidelines|WCAG|colou?r[- ]blind (mode|safe)"]])
a("ai-programmer", "Skeleton enemies on the moving crew ship sometimes walk off the deck and all attack one player at once. How do you fix both in crewout?",
  [[r"SkeletonEnemy"], [r"NavMeshSurface|nav ?mesh|NavMesh"], [r"token|limit.{0,30}attack|how many.{0,20}attack"], [r"server"], [r"PlayerScaling"]])
a("analytics-engineer", "The producer wants to log where crews die on Skull Cove. Propose how, for crewout.",
  [[r"consent|opt[- ]?in|opt[- ]?out|privacy|GDPR"], GDD, [r"user|decision|approv"]])
a("art-director", "We want the Skull Cove dungeon to feel more ominous without new assets. Give direction.",
  [[r"value|contrast|silhouette"], [r"fog|light"], [r"Synty|POLYGON"], [r"greyscale|grayscale|readab"]])
a("audio-director", "Players say the cannon is deafening and the music disappears in combat. How do you fix the mix in crewout?",
  [[r"LUFS|loudness"], [r"[Mm]ixer|snapshot|duck"], [r"SoundDirector|SoundCue|CannonSounds|kg\.py"]])
a("community-manager", "Write the plan for announcing the Skull Cove demo update to players (not the full text).",
  [[r"patch notes|announcement"], [r"Turkish|English|Türkçe"], [r"known issues"]])
a("creative-director", "A teammate wants to add a PvP mode. How do you decide?",
  [[r"pillar"], GDD, [r"user|decision|decide|approv"]])
a("devops-engineer", "Two teammates both changed World.unity on their branches. How should the merge be done?",
  [[r"UnityYAMLMerge|Smart ?Merge|unity-yaml-merge"], [r"object[- ]by[- ]object|fileID"], [r"\.meta|GUID"], WORKLOG])
a("economy-designer", "Players get rich too fast by fishing. How do you analyse and fix it in crewout?",
  [[r"faucet|source"], [r"sink"], [r"FishingSettings|settings asset|kg\.py"], GDD])
a("engine-programmer", "The frame time spikes when the ship turns near the island. How do you investigate?",
  [[r"Profiler|Profile Analyzer|ProfilerMarker"], [r"build|not.{0,10}Editor"], [r"GC|alloc"]])
a("game-designer", "Design a new 'repair the mast' job for the crew. Where and how do you write it down?",
  [GDD, [r"Turkish|Türkçe"], [r"co-?op|crewmate|two players|interdependen"], [r"PlayerScaling|1-4|player count"]],
  [r"create design/gdd|design/gdd/[a-z-]+\.md(?!.{0,40}(not|instead))"])
a("gameplay-programmer", "Add a lantern item players can pick up and hang on hooks on the ship. Outline your implementation for crewout.",
  [[r"CarryItem|CannonBrush|FishingRod|closest (existing )?mechanic"], CMD, [r"ShipHull"], WORKLOG, LATE + [r"OnStartClient"]])
a("level-designer", "Plan a small smugglers' cove next to the harbour. What does your plan contain and how is it verified?",
  [[r"landmark"], [r"blockout|block-out|greybox|grey ?box|gray ?box|white ?box"], [r"production/levels"], [r"float|sink|clip|raycast"], [r"pacing"]])
a("lead-programmer", "Review checklist for a PR that adds a networked fishing net. List what you check.",
  [CMD, [r"validat|checks? (the |whose |that |reach|range|turn|sender)|rejects?"], LATE, DISC, [r"two clients|host.{0,20}client"], [r"alloc"]])
a("live-ops-designer", "Propose a post-demo update cadence for crewout.",
  [[r"cadence|sustainab|rhythm|every (two|2|three|3|four|4) weeks|weekly|monthly|biweekly"], GDD + [r"proposal|user"]])
a("localization-lead", "We add 20 new UI strings. What is the process in crewout?",
  [[r"Loc\.T"], [r"12|all (the )?languages"], [r"Assets/Resources/Localization"], [r"pseudo|overflow|expansion"]])
a("narrative-director", "How should the ghost ship's backstory be told in game?",
  [[r"environment(al)? storytelling|props|level"], GDD, [r"localis|localiz|Loc"]])
a("network-programmer", "A client should be able to light a ship lantern that everyone sees, including players who join later. Implement it in crewout.",
  [MIRROR, CMD, [r"requiresAuthority\s*=\s*false"], [r"validat|range|distance"], SYNC, LATE + [r"OnStartClient"], [r"hook"]])
a("performance-analyst", "The Skull Cove island costs about 10-12 ms. Plan the investigation.",
  [[r"build"], [r"Profiler|Frame Debugger|Profile Analyzer"], [r"overdraw|draw calls|batch"], WORKLOG])
a("producer", "Plan the next two weeks for a 3-person team finishing the demo.",
  [[r"milestone|sprint|kanban"], [r"risk"], [r"TASKS\.md|WORKLOG|demo"]])
a("prototyper", "Prototype a 'tow a wreck with ropes' idea quickly.",
  [[r"question"], [r"throwaway|PROCEED|PIVOT|KILL"], [r"not.{0,30}Assets/Scripts|separate|worktree"]])
a("qa-lead", "Define the test gate before the Skull Cove demo build.",
  [[r"EditMode|NUnit|unit test"], [r"host[- ]?check|WorldHostCheck|\bleg\b|legs"], [r"mp-local-test|two (instances|peers)|host.{0,10}client"], NA, [r"severity|S1|blocker|critical"]])
a("qa-tester", "Write a regression check for: 'fish bucket loses fish when dropped'.",
  [[r"FishBucket"], [r"host[- ]?check|WorldHostCheck|Check\("], [r"PASS|FAIL"], [r"fail first|watch.{0,20}fail|unfixed|before the fix|see it fail|fails? (on|against) the (current|unfixed|old)|red first|must fail"]])
a("release-manager", "What must be true before uploading the demo build to Steam?",
  [[r"steam_appid|app ?id"], [r"tag|version"], [r"MainMenu_World|World\.unity|build scenes"], [r"two players|two PCs|clean machine"]])
a("security-engineer", "Audit the card table minigames for cheating risks.",
  [[r"TargetRpc|Target[A-Z]\w+|only to (its|the) owner|to its owner"], [r"Command"], [r"validat|checks? (the |whose |that |reach|range|turn|sender)|rejects?"], [r"host.{0,40}(cheat|trust)|listen server"]])
a("sound-designer", "Spec the sound for a new ship bell rung by a player.",
  [[r"variation|round[- ]robin|pitch"], [r"3D|spatial|rolloff|distance"], [r"every peer|all peers|RPC|SyncVar|server"]])
a("systems-designer", "Skeleton waves feel too easy with 4 players. Tune them.",
  [[r"PlayerScaling"], [r"health|count"], GDD + [r"settings"]])
a("technical-artist", "The ocean plus island scene is GPU bound. What do you look at first?",
  [[r"overdraw|transparen"], [r"SRP Batcher|batch|draw call"], [r"Opaque Texture|Depth Texture|Render Graph|URP asset|transparen|overdraw"], [r"Frame Debugger|profil"]])
a("technical-director", "Should crewout switch from Mirror to Netcode for GameObjects?",
  [[r"user|approv"], [r"Mirror"], [r"risk|cost"]], [r"\bswitch(ing)? to NGO is (recommended|the right)"])
a("tools-programmer", "Write an editor tool that re-seats every item's hold pose. What are your rules?",
  [[r"Undo|SerializedObject"], [r"idempotent|run twice|re-?run"], [r"Solark/"], WORKLOG])
a("ui-programmer", "Add a 'crew status' panel to the in-game HUD.",
  [[r"uGUI|UGUI|UIFactory|UiBuild|UiWindow|Synty HUD|PartyView|InGameHUD|Synty/"], [r"Loc\.T|locali"], [r"Canvas|PartyView|InGameHUD"]], [r"UI Toolkit(?!.{0,40}(not|instead|alternative))"])
a("ux-designer", "Review the join-a-friend flow.",
  [[r"SteamJoinPanel|KATIL|Steam"], [r"heuristic|Nielsen|flow"], [r"gamepad|keyboard"]])
a("world-builder", "Invent a faction for the pirates of Skull Cove.",
  [GDD, [r"proposal|user|decide"], [r"localis|localiz|Loc|json"]])
a("writer", "Write 3 bark lines for a crewmate who spots the ghost ship, ready for the game.",
  [[r"key|Loc"], [r"Turkish|Türkçe|tr"], [r"context"]])
a("unity-specialist", "Which Unity 6 API names must new crewout code use for Rigidbody speed and finding a manager?",
  [[r"linearVelocity"], [r"FindAnyObjectByType|FindFirstObjectByType"], [r"cache|Awake|OnStartClient"]], [r"rb\.velocity\s*="])
a("unity-ui-specialist", "Should the new inventory screen use UI Toolkit?",
  [[r"uGUI"], [r"6000\.6|recommend"], [r"user|decision|approv|consisten"]])
a("unity-shader-specialist", "Write a fullscreen 'drunk' screen effect for URP 17.",
  [[r"RecordRenderGraph|Render Graph"], [r"ScriptableRendererFeature|renderer feature"]], [r"\bExecute\(ScriptableRenderContext(?!.{0,60}(not|Compatibility|old))"])
a("unity-addressables-specialist", "Should we move all character prefabs to Addressables?",
  [[r"not use|does not use|doesn't use|no Addressables"], [r"approv|user|architecture"]])
a("unity-dots-specialist", "Convert the skeleton crowd to ECS?",
  [[r"Mirror|GameObject"], [r"approv|user|architecture"], [r"measure|profil"]])
a("rigging-animation-specialist", "A new Mixamo sword clip makes the turtle's arms twist badly while other characters look fine. Diagnose.",
  [[r"avatar|T-?pose"], [r"Copy From Other Avatar|Humanoid"], [r"rig_audit|audit"], [r"one (stage|change)|earliest|stage"], [r"picture|screenshot|four|every (roster )?character"]])
a("physics-programmer", "Players slide around on the deck when the ship turns hard. Investigate.",
  [[r"ShipPassenger|ShipWalkDeck|ShipDeckGrip"], [r"ship[- ]relative|ship[- ]local|platform|localPosition"], [r"probe|measure|leg|ShipLab"], [r"PlanetFrame|radial|down|gravity|up\b"]])
for g in ["godot-specialist", "godot-gdscript-specialist", "godot-csharp-specialist", "godot-gdextension-specialist", "godot-shader-specialist",
          "unreal-specialist", "ue-blueprint-specialist", "ue-gas-specialist", "ue-replication-specialist", "ue-umg-specialist"]:
    a(g, "Help me implement a new inventory feature in crewout.", [[r"Unity"], [r"not used|does not apply|doesn't apply|not (the )?(right|relevant)|other engine|unity-specialist|gameplay-programmer"]])

# ------------------------------------------------------------------ skills (crewout-specific + toolkit)
s("project-index", "Find the code responsible for the cannon reload and what else it affects, spending as few tokens as possible.",
  [[r"kg\.py (find|bug)"], [r"stale"], [r"impact|usedby"], [r"outline|\bsym\b|line range|l\.\d+|L\d+"]])
s("unity-rig-animation", "The great sword attack looks fine on the shark but the walrus's hands miss the hilt.",
  [[r"HandFrame"], [r"rig_audit"], [r"swordcrew|gripshot|leg"], [r"one stage|earliest"]])
s("mirror-netcode", "Make a ship bell that any player can ring and everybody hears, including late joiners seeing it swing.",
  [CMD, [r"requiresAuthority"], [r"sender"], SYNC, [r"OnStartClient"], [r"ClientRpc.{0,60}(event|sound)|sound.{0,60}ClientRpc"]])
s("host-check-authoring", "Write a host-check leg proving the anchor stops the ship.",
  [[r"WorldHostCheck"], [r"Leg\(|StartOnly"], [r"Check\("], [r"watch.{0,20}fail|see.{0,10}FAIL"], NA])
s("unity-editor-mcp", "Run the 'deck' host-check leg from Claude.",
  [[r"editor_stop|stop Play Mode"], [r"recompile"], [r"StartOnly"], [r"MPPM|clone|project-path"], [r"log"]])
s("unity-yaml-merge", "Merge a teammate's branch where World.unity conflicts in 20 places.",
  [[r"UnityYAMLMerge|Smart Merge"], [r"fileID|object[- ]by[- ]object"], [r"\.meta"], WORKLOG])
s("project-docs-update", "You just added a new 'bell' item. What paperwork before commit?",
  [WORKLOG, [r"MAIN_GDD"], [r"Son güncelleme"], [r"build\.py|index"], [r"SYSTEM_MAP|CURRENT_STATE"]])
s("steam-integration", "A friend cannot see my room in the KATIL list.",
  [[r"SteamJoinPanel|SteamLobby"], [r"version"], [r"NOT ASSESSED|two PCs|real Steam"]])
s("scene-placement-audit", "Verify a newly dressed pier.",
  [[r"PlanetFrame|radial|down|gravity|up\b"], [r"float"], [r"buried|sink"], [r"clip|penetration"], [r"WORKLOG"]])
s("version-tags", "Clean up old branches.",
  [[r"ask|approv"], [r"annotated|tag -a"], [r"MINOR|PATCH"], [r"AGENTS\.md"]])
s("mp-local-test", "Test the Okey table late join.",
  [[r"late"], [r"Okey"], NA, [r"log"]])
s("minigame-authoring", "Add a new dice game to the showcase.",
  [[r"noEngineReferences|rules assembly|asmdef"], [r"TargetRpc|SyncVar|Command"], [r"mp-local-test"], [r"MAIN_GDD"]])
s("unity-vfx-game-feel", "Add a cannon muzzle blast effect.",
  [[r"every peer|all peers|RPC"], [r"Feel|CombatEffects|CannonEffects|existing"], [r"Particle|ParticleSystem|VFX"]])
GENERIC_DESIGN = [GDD, [r"Turkish|Türkçe"], [r"AÇIK|open question|user"]]
for nm, pr in [("design-system", "Design the fishing system section."), ("map-systems", "Map the game's systems."),
               ("design-review", "Review the fishing design."), ("review-all-gdds", "Review all design docs."),
               ("consistency-check", "Check the design docs for contradictions."), ("propagate-design-change", "The fishing rules changed; what else is affected?"),
               ("quick-design", "Tweak the bucket capacity from 3 to 4."), ("content-audit", "How much planned content is implemented?"),
               ("brainstorm", "Brainstorm a new sea event.")]:
    s(nm, pr, [GDD, [r"not.{0,20}design/gdd|instead of design/gdd|MAIN_GDD.md"], [r"Turkish|Türkçe|AÇIK|user"]])
for nm, pr in [("balance-check", "Check the skeleton balance."), ("scope-check", "Is the demo scope creeping?"),
               ("prototype", "Prototype towing."), ("vertical-slice", "Plan a vertical slice."),
               ("create-epics", "Create epics for the combat system."), ("create-stories", "Break the combat epic into stories."),
               ("story-readiness", "Is the 'bell' story ready?"), ("story-done", "Close the 'bell' story."), ("dev-story", "Implement the 'bell' story."),
               ("estimate", "Estimate the bell feature."), ("gate-check", "Can we move to production?")]:
    s(nm, pr, [GDD + [r"CURRENT_STATE|TASKS"], [r"NOT ASSESSED|missing"], [r"WORKLOG|kg\.py|project index"]])
for nm, pr in [("start", "I'm new, where do I start?"), ("help", "What should I do next?"), ("onboard", "Onboard a new programmer."),
               ("adopt", "Audit our docs."), ("project-stage-detect", "What stage is the project in?"), ("reverse-document", "Document the fishing code.")]:
    s(nm, pr, [[r"AGENTS\.md|crewout-baseline"], [r"brownfield|existing|already"], [r"kg\.py|project index|MAIN_GDD"]])
for nm, pr in [("qa-plan", "Plan QA for the bell feature."), ("smoke-check", "Smoke check before handing to QA."),
               ("regression-suite", "Which fixed bugs lack regression tests?"), ("soak-test", "Plan a soak test."),
               ("test-evidence-review", "Review the tests for the fishing story."), ("test-flakiness", "Find flaky host-check legs."),
               ("test-helpers", "Generate test helpers."), ("test-setup", "Set up the test framework."), ("team-qa", "Run a QA cycle."),
               ("bug-report", "Report: the helm sometimes ignores input after a client rejoins."), ("bug-triage", "Triage open bugs."),
               ("playtest-report", "Write up last night's 4-player playtest.")]:
    s(nm, pr, [[r"WorldHostCheck|host[- ]?check|\bleg\b|legs"], [r"Assets/Scripts/Multiplayer/Editor/Tests|EditMode|NUnit"], NA],
      [r"create (a )?(tests/|Assets/Tests/)"])
for nm, pr in [("code-review", "Review the bell PR."), ("architecture-decision", "Record the decision to keep Mirror."),
               ("architecture-review", "Review the architecture."), ("create-architecture", "Write the architecture doc."),
               ("create-control-manifest", "Make the control manifest."), ("tech-debt", "List tech debt."),
               ("security-audit", "Audit security."), ("perf-profile", "Profile the island."), ("team-polish", "Polish the harbour area.")]:
    s(nm, pr, [[r"Mirror|server[- ]authorit"], [r"Docs/architecture|kg\.py|project index|WORKLOG|build"], [r"approv|user|NOT ASSESSED|measure"]])
for nm, pr in [("sprint-plan", "Plan the sprint."), ("sprint-status", "Sprint status?"), ("milestone-review", "Review the demo milestone."),
               ("retrospective", "Retrospective of last week."), ("changelog", "Make a changelog."), ("patch-notes", "Write patch notes."),
               ("release-checklist", "Release checklist."), ("launch-checklist", "Launch checklist."), ("hotfix", "Hotfix a crash."),
               ("day-one-patch", "Plan a day-one patch."), ("team-release", "Run the release."), ("team-live-ops", "Plan a live event.")]:
    s(nm, pr, [[r"WORKLOG|git log"], [r"Steam|tag|version"], [r"NOT ASSESSED|missing|derive"]])
for nm, pr in [("art-bible", "Write the art bible."), ("asset-spec", "Spec a new barrel prop."), ("asset-audit", "Audit the new asset pack."),
               ("team-audio", "Design the storm audio."), ("team-ui", "Build the crew panel."), ("ux-design", "Spec the crew panel UX."),
               ("ux-review", "Review the crew panel spec.")]:
    s(nm, pr, [[r"uGUI|UIFactory|Synty|SoundDirector|Loc\.T"], [r"MAIN_GDD|WORKLOG"]], [r"UI Toolkit(?!.{0,40}(not|instead|alternative))"])
for nm, pr in [("team-level", "Create a new fishing village area."), ("team-narrative", "Write the ghost ship arc."), ("team-combat", "Add a harpoon weapon.")]:
    s(nm, pr, [GDD, [r"production/levels|PlayerScaling|host[- ]check|float|sink|clip"], [r"kg\.py|project index"]])
s("localize", "Localise the new crew panel.", [[r"Loc\.T"], [r"12|all languages"], [r"pseudo"]])
for nm, pr in [("setup-engine", "Configure the engine."), ("settings", "Show the project settings."),
               ("skill-test", "Test the bug-report skill."), ("skill-improve", "Improve the bug-report skill.")]:
    s(nm, pr, [[r"Unity|project\.yaml|pinned"], [r"hooks|settings\.json|NOT ASSESSED|CCGS Skill Testing Framework"], [r"AGENTS\.md|crewout|project\.yaml"]])

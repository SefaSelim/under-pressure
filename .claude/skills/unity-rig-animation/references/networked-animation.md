# Animation over the network (Mirror)

Sources: `sources.md` [N1]-[N3], [O5].

## What crewout already does

- `NetworkPlayerAnimation` replicates **locomotion state and look direction**; remote characters run the same Animator
  locally from those values. The pose stream (`NetworkPlayerAnimation.PoseStream`) is unreliable, sequenced, ship
  relative (positions in shorts at 2 mm), because every pose stream became unreliable on 2026-10-17 to cut load.
- Weapon blows: the server owns the count/move (`HeavySwingNumber`, SyncVar `heavyMove`), each peer plays the clip
  from it, `HeavyBlowClock` (unit tested) times the hit — gameplay never waits for an Animation Event.
- Station poses (helm, capstan, cannon) are derived on each peer from replicated station state (who holds the wheel,
  wheel angle), not streamed bone by bone.

## Rules

- **Replicate intent and state, not bones**: parameters (speed, direction, stance, carried item kind, seated) as
  SyncVars or in the pose stream; each peer animates locally. Bones only where nothing else can reconstruct them.
- **Late joiners**: anything a joiner must see (seated, carrying, stance, current blow) is a SyncVar/Sync collection,
  never only a one-shot RPC or trigger. Mirror's NetworkAnimator does not sync triggers directly
  (`NetworkAnimator.SetTrigger`), and for NGO "late joining clients are synchronized with the Animator's current
  state", not past triggers [N1][N2] — do not rely on triggers for persistent poses.
- **Owner vs others**: owner-only feel (first-person arm sway, recoil) stays local; anything others must see goes
  through state.
- **Server timing**: hits, catches and damage are decided by server clocks/state; Animation Events are cosmetic
  (sound, dust) because they can be skipped at low frame rates or high speeds [O5].
- **Bandwidth**: send on change, at a sync interval; quantise angles/positions (as the pose stream does).
- **Test**: owner, the other peer and a late joiner see the same pose (`mp-local-test`); a disconnect mid-blow or
  mid-carry leaves no stuck pose on the others.

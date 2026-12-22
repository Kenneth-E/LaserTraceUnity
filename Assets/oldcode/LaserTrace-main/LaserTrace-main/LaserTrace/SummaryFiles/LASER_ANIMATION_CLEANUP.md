# Laser Animation VideoPlayer Cleanup Process

## Overview
Laser animations use AVPlayer instances stored in `MediaWebViewCache.videoPlayers` and WKWebView instances stored in `laserCache`. This document explains how these are cleaned up.

## Storage Structure

### Laser Cache (`laserCache`)
- **Type**: `[String: WKWebView]`
- **Key Format**: `"{mediaName}_{row}_{col}"` (e.g., "Laser_Right_2_3")
- **Purpose**: Stores WKWebView instances that display laser animations at specific grid positions
- **Location**: `MediaWebViewCache.laserCache`

### Video Players (`videoPlayers`)
- **Type**: `[String: AVPlayer]`
- **Key Format**: Media name (e.g., "Laser_Right")
- **Purpose**: Stores AVPlayer instances that control video playback
- **Location**: `MediaWebViewCache.videoPlayers`

## Cleanup Methods

### 1. Automatic Cleanup (`cleanupExcessVideos()`)
- **Trigger**: Called when memory usage is high or periodically
- **Threshold**: `maxLaserVideos = 10` (reduced to 5 in aggressive mode)
- **Process**:
  1. Checks if `laserCache.count > maxLaserVideos`
  2. Removes oldest entries from `laserCache` (FIFO)
  3. **Note**: This only removes WKWebView instances, not AVPlayer instances
  4. AVPlayer cleanup happens separately when videoPlayers exceed limits

### 2. General Cleanup (`cleanup()`)
- **Trigger**: Called by `AnimationManager.cleanup()` or during level transitions
- **Process**:
  1. Pauses all non-background video players
  2. Seeks all players to zero
  3. Removes observers
  4. Clears `laserCache` completely
  5. **Note**: Does NOT remove videoPlayers from dictionary (they're paused but kept)

### 3. Force Cleanup (`forceCleanup()`)
- **Trigger**: Called during aggressive memory cleanup or app lifecycle events
- **Process**:
  1. Pauses all non-background video players
  2. Calls `player.replaceCurrentItem(with: nil)` to release video resources
  3. Removes non-background players from `videoPlayers` dictionary
  4. Removes player layers from superlayers
  5. Clears `laserCache`
  6. **Note**: This is the most aggressive cleanup and actually removes players

### 4. Aggressive Cleanup (`clearAllCachesAggressive()`)
- **Trigger**: Called during severe memory pressure
- **Process**:
  1. Stops loading on all web views
  2. Clears HTML content
  3. Clears `laserCache` completely
  4. Pauses all video players
  5. Seeks all players to zero
  6. **Note**: Does NOT remove players from dictionary, but releases their resources

## Cleanup Flow During Gameplay

### Normal Operation
1. Laser animations are created on-demand via `getLaserWebView(for:at:)`
2. Each animation gets a unique key: `"{mediaName}_{row}_{col}"`
3. WebViews are cached in `laserCache` for reuse
4. AVPlayers are shared by media name (not position-specific)

### Memory Pressure
1. `cleanupExcessVideos()` is called
2. Oldest laser web views are removed from `laserCache`
3. If `videoPlayers.count > maxVideoPlayers (15)`, non-background players are removed
4. Player layers are removed from superlayers

### Level Transition
1. `AnimationManager.cleanup()` is called
2. This calls `MediaWebViewCache.shared.cleanup()`
3. All laser web views are cleared from `laserCache`
4. All non-background video players are paused
5. Players remain in dictionary but are paused

### App Background/Foreground
1. `forceCleanup()` may be called
2. All non-background players are removed from `videoPlayers`
3. `laserCache` is cleared
4. When app returns to foreground, players are recreated on-demand

## Key Points

1. **Laser WebViews** (in `laserCache`) are cleaned up more aggressively than video players
2. **Video Players** (in `videoPlayers`) are kept longer but paused when not needed
3. **Position-specific cleanup**: Each grid position gets its own web view, but players are shared by media name
4. **Background preservation**: Background videos are never cleaned up (though we're removing backgrounds now)
5. **On-demand recreation**: When a laser animation is needed and the web view was cleaned up, it's recreated automatically

## Potential Issues

1. **Memory Leaks**: If `laserCache` entries aren't properly removed, web views can accumulate
2. **Player Retention**: Video players may be kept in dictionary even when not used (paused state)
3. **Layer Cleanup**: Player layers need to be explicitly removed from superlayers to prevent memory leaks
4. **Observer Cleanup**: Observers must be removed to prevent retain cycles

## Recommendations

1. Monitor `laserCache.count` and `videoPlayers.count` during gameplay
2. Ensure `forceCleanup()` is called during level transitions
3. Verify player layers are removed when players are cleaned up
4. Check that observers are properly removed to prevent retain cycles


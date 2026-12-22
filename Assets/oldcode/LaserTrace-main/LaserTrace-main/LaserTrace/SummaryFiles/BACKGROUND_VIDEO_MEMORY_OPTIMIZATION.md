# Background Video Memory Optimization

## **🎯 Problem Clarified**

After understanding the requirements better, the issue is **not** that background videos are running when they shouldn't be (they **should** run in the main menu). The real problem is that **memory isn't being cleaned up properly** while idling in the main menu, causing memory accumulation over time.

## **🔍 Root Cause Analysis**

The background videos are **working correctly** but causing memory accumulation due to:

1. **Video frame buffers** not being released efficiently
2. **Memory allocation** during video processing accumulating over time
3. **Resource management** not being aggressive enough during idle periods
4. **Background processing** memory not being cleaned up periodically

## **🔧 Memory Optimization Solution**

Instead of removing background videos, we implement **memory optimization** that works **with** the background videos:

### **1. Smart Resource Cleanup**

**Preserve Background Videos, Clean Up Others:**
```swift
// Find non-background video players to clean up first
let backgroundVideoNames = ["Background_Gameplay", "Background_Menu"]
let nonBackgroundPlayers = videoPlayers.filter { !backgroundVideoNames.contains($0.key) }

if nonBackgroundPlayers.count > 0 {
    let keysToRemove = Array(nonBackgroundPlayers.keys.prefix(excessCount))
    
    for key in keysToRemove {
        if let player = videoPlayers[key] {
            player.pause()
            player.seek(to: .zero)
            videoPlayers.removeValue(forKey: key)
        }
    }
}
```

### **2. Background Video Memory Optimization**

**Optimize Background Videos Without Stopping Them:**
```swift
private func optimizeBackgroundVideoMemory() {
    for videoName in backgroundVideoNames {
        guard let player = videoPlayers[videoName],
              let playerItem = player.currentItem else { continue }
        
        // MEMORY OPTIMIZATION: Reduce buffer size for background videos
        if playerItem.preferredForwardBufferDuration > 1.0 {
            playerItem.preferredForwardBufferDuration = 1.0
        }
        
        // MEMORY OPTIMIZATION: Let system manage bitrate
        if playerItem.preferredPeakBitRate > 0 {
            playerItem.preferredPeakBitRate = 0
        }
        
        // MEMORY OPTIMIZATION: Reduce player layer memory usage
        if let playerLayer = playerLayers[videoName] {
            playerLayer.shouldRasterize = true
            playerLayer.rasterizationScale = 0.5
        }
    }
}
```

### **3. Threshold-Based Cleanup**

**Clean Up When Resources Exceed Limits:**
```swift
// MEMORY OPTIMIZATION: Clean up excessive video players
if videoPlayers.count > maxVideoPlayers {
    let excessCount = videoPlayers.count - maxVideoPlayers
    // Clean up non-background players first
}

// MEMORY OPTIMIZATION: Clean up excessive player layers
if playerLayers.count > maxPlayerLayers {
    let excessCount = playerLayers.count - maxPlayerLayers
    // Clean up non-background layers first
}

// MEMORY OPTIMIZATION: Clean up excessive web views
if totalWebViews > maxWebViews {
    let excessCount = totalWebViews - maxWebViews
    // Clean from idle cache first, preserve background
}
```

## **📊 How It Works**

### **1. Preserve Background Videos**
- Background videos continue running as intended
- No interruption to user experience
- Videos remain visible and functional

### **2. Clean Up Other Resources**
- Remove excessive non-background video players
- Clean up unused player layers
- Remove excessive web views from idle/laser caches
- Clean up stale timers and observers

### **3. Optimize Background Video Memory**
- Reduce buffer sizes to save memory
- Let system manage bitrate efficiently
- Optimize player layer memory usage
- Maintain video quality while reducing memory footprint

## **🚀 Benefits**

1. **Background Videos Keep Running** - User experience preserved
2. **Memory Usage Stabilized** - No more accumulation during idle
3. **Resource Efficiency** - Only necessary resources are kept
4. **Performance Maintained** - Background videos remain smooth
5. **Automatic Cleanup** - Memory optimization happens automatically

## **🔍 Monitoring**

### **Debug Logging**
The optimization includes comprehensive logging:
```
🧹 MEMORY OPTIMIZATION: Cleaned up 3 excessive video players
🧹 MEMORY OPTIMIZATION: Cleaned up 2 excessive player layers
🧹 BACKGROUND VIDEO OPTIMIZATION: Reduced buffer for Background_Menu
🧹 MEMORY OPTIMIZATION: Cleaned up 1 stale observer token
```

### **Performance Metrics**
- Monitor memory usage during idle periods
- Track resource cleanup frequency
- Measure background video performance
- Verify memory optimization effectiveness

## **🎯 Expected Results**

### **Before Optimization:**
- Background videos running (correct)
- Memory accumulating during idle periods
- Resource counts growing over time
- Potential memory leaks

### **After Optimization:**
- Background videos running (correct)
- Memory usage stable during idle periods
- Resource counts maintained at optimal levels
- No memory accumulation

## **🎯 Testing**

To verify the memory optimization is working:

1. **Start the app** - background videos should be created and running
2. **Navigate to main menu** - background video should continue playing
3. **Leave app idle** - memory usage should remain stable
4. **Monitor resource counts** - should not grow indefinitely
5. **Check background video** - should continue playing smoothly

## **Conclusion**

This memory optimization approach:

- **Preserves background video functionality** as intended
- **Cleans up excessive resources** to prevent memory accumulation
- **Optimizes background video memory usage** without stopping playback
- **Maintains user experience** while improving memory efficiency

The result should be **stable memory usage during idle periods** while keeping the background videos running smoothly in the main menu. 
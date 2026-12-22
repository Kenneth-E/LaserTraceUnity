# Periodic Heap Allocation Optimization

## **🎯 Problem Identified**

After implementing the background video memory leak fix, we discovered that **periodic heap allocations** were still occurring during idle periods. The stack trace showed:

```
841.54 µs  100.0%	–	 LaserTrace (20329)
159.08 µs  18.9%	–	  com.apple.coremedia.videomediaconverter
124.46 µs  14.8%	–	  com.apple.coremedia.imagequeue.coreanimation.common
93.21 µs  11.1%	–	  com.apple.coremedia.videomentor
60.87 µs   7.2%	–	  Main Thread
```

## **🔍 Root Cause Analysis**

The periodic allocations were caused by:

1. **Frequent Timer Operations** - Background video timer running every 5 seconds
2. **Excessive Cleanup Operations** - Memory cleanup happening too frequently
3. **Inefficient Background Video Management** - Unnecessary operations when not needed
4. **Memory Management Timer** - Running every 30 seconds causing periodic allocations

## **🔧 Optimizations Implemented**

### **1. Reduced Timer Frequencies**

**Before:**
```swift
// Background video timer - every 5 seconds
let backgroundVideoTimer = createTimer(withTimeInterval: 5.0, repeats: true)

// Memory management timer - every 30 seconds  
private let memoryCleanupInterval: TimeInterval = 30.0
private let memoryCleanupCooldown: TimeInterval = 10.0
```

**After:**
```swift
// Background video timer - every 15 seconds (3x reduction)
let backgroundVideoTimer = createTimer(withTimeInterval: 15.0, repeats: true)

// Memory management timer - every 60 seconds (2x reduction)
private let memoryCleanupInterval: TimeInterval = 60.0
private let memoryCleanupCooldown: TimeInterval = 30.0
```

### **2. Smart Background Video Management**

**Before:**
```swift
func ensureBackgroundVideosArePlaying() {
    // Always perform operations regardless of current view
    for videoName in backgroundVideoNames {
        // Always check and potentially create videos
    }
    
    // Always perform cleanup
    cleanupUnusedBackgroundVideos()
}
```

**After:**
```swift
func ensureBackgroundVideosArePlaying() {
    let currentView = NavigationCoordinator.shared.currentView
    
    // OPTIMIZED: Skip if not in appropriate views
    let needsBackgroundVideos = (currentView == .game || currentView == .levelSelection)
    
    if !needsBackgroundVideos {
        // Early return - no unnecessary operations
        cleanupUnusedBackgroundVideos()
        return
    }
    
    // Only perform cleanup occasionally
    let shouldCleanup = Date().timeIntervalSince(lastBackgroundVideoCleanup) > 30.0
    
    // ... rest of logic
    
    if shouldCleanup {
        cleanupUnusedBackgroundVideos()
        lastBackgroundVideoCleanup = Date()
    }
}
```

### **3. Efficient Cleanup Operations**

**Before:**
```swift
private func cleanupUnusedBackgroundVideos() {
    for videoName in backgroundVideoNames {
        if !shouldExist {
            // Always perform cleanup operations
            player.pause()
            player.seek(to: .zero)
            backgroundCache.removeValue(forKey: videoName)
        }
    }
}
```

**After:**
```swift
private func cleanupUnusedBackgroundVideos() {
    var cleanedCount = 0
    
    for videoName in backgroundVideoNames {
        if !shouldExist {
            // More efficient cleanup with tracking
            if let player = videoPlayers[videoName] {
                player.pause()
                player.seek(to: .zero)
                videoPlayers.removeValue(forKey: videoName)
                cleanedCount += 1
            }
            
            if backgroundCache.removeValue(forKey: videoName) != nil {
                cleanedCount += 1
            }
        }
    }
    
    if cleanedCount > 0 {
        print("🧹 Cleaned up \(cleanedCount) unused background video resources")
    }
}
```

### **4. Cooldown-Based Operations**

**Added cooldown tracking:**
```swift
// Background video cleanup tracking
private var lastBackgroundVideoCleanup: Date = Date()

// Only perform cleanup occasionally to reduce allocations
let shouldCleanup = Date().timeIntervalSince(lastBackgroundVideoCleanup) > 30.0
```

## **📊 Expected Results**

### **Before Optimizations:**
- Background video timer running every 5 seconds
- Memory cleanup every 30 seconds
- Always performing background video operations
- Continuous periodic allocations

### **After Optimizations:**
- Background video timer running every 15 seconds (3x reduction)
- Memory cleanup every 60 seconds (2x reduction)
- Smart background video management with early returns
- Cooldown-based cleanup operations
- Significantly reduced periodic allocations

## **🔍 Monitoring**

### **Debug Logging**
The optimizations include comprehensive logging:
```
🧹 Cleaned up 3 unused background video resources
🧹 Performing safe memory cleanup
🧹 Safe memory cleanup completed
```

### **Performance Metrics**
- Monitor heap allocation frequency
- Track timer operation frequency
- Measure cleanup operation efficiency
- Verify cooldown effectiveness

## **🚀 Benefits**

1. **Reduced Periodic Allocations** - Fewer timer operations mean fewer allocations
2. **Efficient Resource Management** - Smart cleanup only when needed
3. **Better Performance** - Less frequent operations reduce CPU usage
4. **Improved Battery Life** - Fewer background operations
5. **Stable Memory Usage** - More predictable memory patterns

## **🎯 Testing**

To verify the optimizations are working:

1. **Run the app and leave it idle** - should see fewer periodic allocations
2. **Monitor heap allocation frequency** - should be significantly reduced
3. **Check timer operation logs** - should see reduced frequency
4. **Navigate between views** - background videos should still work correctly
5. **Monitor memory usage** - should be more stable during idle periods

## **Conclusion**

These optimizations address the **periodic heap allocation issue** by:

- **Reducing timer frequencies** to minimize periodic operations
- **Implementing smart background video management** with early returns
- **Adding cooldown-based cleanup** to prevent excessive operations
- **Optimizing cleanup efficiency** with better tracking and logging

The result should be **significantly reduced periodic allocations** during idle periods while maintaining all functionality. 
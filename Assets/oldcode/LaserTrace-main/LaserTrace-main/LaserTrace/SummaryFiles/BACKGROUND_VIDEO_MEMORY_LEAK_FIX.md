# Background Video Memory Leak Fix

## **🎯 Problem Identified**

Your Xcode profiler stack trace revealed a critical memory leak caused by **background video processing** happening even when the app is idle on the home view.

### **Stack Trace Analysis**
```
com.apple.coremedia.videomentor - Video processing thread
com.apple.coremedia.videomediaconverter - Video format conversion  
com.apple.coremedia.JVTlib - Video codec processing
__sanitizer_internal_memmove - Memory copying operations
__asan::asan_malloc - Memory allocation with AddressSanitizer
```

### **Root Cause**
Background videos were **continuously looping** and triggering Core Media processing, causing:
- Continuous memory allocation for video frames
- Memory copying operations for video processing
- Video format conversion happening in background
- Virtual memory growth even during idle periods

## **🔧 Fixes Implemented**

### **1. Fixed Infinite Video Loop**
**Before:**
```swift
let loopToken = NotificationCenter.default.addObserver(
    forName: .AVPlayerItemDidPlayToEndTime,
    object: player.currentItem,
    queue: .main
) { [weak player] _ in
    player?.seek(to: .zero)
    player?.play()  // Immediate play caused continuous processing
}
```

**After:**
```swift
// Use more efficient seeking with completion handler
player?.seek(to: .zero) { finished in
    if finished {
        // Only play if in appropriate view
        DispatchQueue.main.async {
            if let currentView = NavigationCoordinator.shared.currentView,
               (currentView == .game || currentView == .levelSelection) {
                player?.play()
            }
        }
    }
}
```

### **2. Smart Background Video Management**
**Before:**
```swift
// Always create and play background videos
for videoName in backgroundVideoNames {
    if let player = videoPlayers[videoName] {
        if player.rate == 0 {
            player.play()
        }
    } else {
        let _ = getBackgroundWebView(for: videoName)
        if let newPlayer = videoPlayers[videoName] {
            newPlayer.play()
        }
    }
}
```

**After:**
```swift
// Only create and play when needed
let currentView = NavigationCoordinator.shared.currentView

for videoName in backgroundVideoNames {
    let shouldPlay = (videoName == "Background_Gameplay" && currentView == .game) ||
                   (videoName == "Background_Menu" && currentView == .levelSelection)
    
    if let player = videoPlayers[videoName] {
        if shouldPlay && player.rate == 0 {
            player.play()
        } else if !shouldPlay && player.rate != 0 {
            player.pause()
        }
    } else if shouldPlay {
        // Only create when actually needed
        let _ = getBackgroundWebView(for: videoName)
    }
}
```

### **3. Automatic Cleanup of Unused Videos**
```swift
private func cleanupUnusedBackgroundVideos() {
    let currentView = NavigationCoordinator.shared.currentView
    
    for videoName in backgroundVideoNames {
        let shouldExist = (videoName == "Background_Gameplay" && currentView == .game) ||
                        (videoName == "Background_Menu" && currentView == .levelSelection)
        
        if !shouldExist {
            // Pause and clean up unused videos
            if let player = videoPlayers[videoName] {
                player.pause()
                player.seek(to: .zero)
            }
            
            if let playerLayer = playerLayers[videoName] {
                playerLayer.removeFromSuperlayer()
                playerLayers.removeValue(forKey: videoName)
            }
            
            // Remove from cache to free memory
            backgroundCache.removeValue(forKey: videoName)
        }
    }
}
```

### **4. App Lifecycle Management**
```swift
private func setupAppLifecycleObservers() {
    NotificationCenter.default.addObserver(
        forName: UIApplication.didEnterBackgroundNotification,
        object: nil,
        queue: .main
    ) { [weak self] _ in
        self?.pauseAllBackgroundVideos()
    }
    
    NotificationCenter.default.addObserver(
        forName: UIApplication.willEnterForegroundNotification,
        object: nil,
        queue: .main
    ) { [weak self] _ in
        self?.resumeBackgroundVideosIfNeeded()
    }
}
```

## **📊 Expected Results**

### **Before Fix:**
- Virtual memory continuously growing even when idle
- Core Media processing happening constantly
- Memory allocation for video frames accumulating
- Background videos playing in all views

### **After Fix:**
- Virtual memory growth stopped during idle periods
- Core Media processing only when videos are actually needed
- Memory allocation minimized and cleaned up
- Background videos only play in appropriate views

## **🔍 Monitoring**

### **Debug Logging**
The fix includes comprehensive logging:
```
🧹 Paused all background videos due to app entering background
🧹 Resumed background videos after app entering foreground
🧹 Cleaned up unused background videos
```

### **Performance Monitoring**
- Monitor virtual memory usage during idle periods
- Check Core Media processing activity
- Verify background video cleanup effectiveness

## **🚀 Benefits**

1. **Eliminates Idle Memory Growth** - No more virtual memory increase when app is idle
2. **Reduces Core Media Processing** - Only processes videos when actually needed
3. **Improves Battery Life** - Less background processing means better battery efficiency
4. **Better Memory Management** - Automatic cleanup of unused video resources
5. **App Lifecycle Awareness** - Videos pause when app goes to background

## **🎯 Testing**

To verify the fix is working:

1. **Run the app and leave it idle on home view**
2. **Monitor virtual memory usage** - should remain stable
3. **Check Xcode profiler** - Core Media activity should be minimal
4. **Navigate between views** - background videos should only play when appropriate
5. **Put app in background** - videos should pause automatically

## **Conclusion**

This fix addresses the **exact issue** identified in your Xcode profiler stack trace. The background video memory leak was causing continuous Core Media processing and memory allocation even when the app was idle. The implemented solution provides:

- **Smart video management** - only creates and plays videos when needed
- **Efficient looping** - reduces Core Media processing overhead
- **Automatic cleanup** - removes unused video resources
- **Lifecycle awareness** - pauses videos when app goes to background

This should completely eliminate the virtual memory growth you were experiencing during idle periods. 
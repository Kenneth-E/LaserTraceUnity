//
//  AppDelegate.swift
//  LaserTrace
//
//  Created by Kenneth Elsman on 1/31/25.
//

import UIKit
import SwiftUI

@main
class AppDelegate: UIResponder, UIApplicationDelegate {

    var window: UIWindow?

    func application(_ application: UIApplication, didFinishLaunchingWithOptions launchOptions: [UIApplication.LaunchOptionsKey: Any]?) -> Bool {
        // Create the window
        window = UIWindow(frame: UIScreen.main.bounds)
        
        // Create the SwiftUI main view
        let mainView = MainView()
        let hostingController = UIHostingController(rootView: mainView)
        
        // Set the root view controller
        window?.rootViewController = hostingController
        window?.makeKeyAndVisible()
        
        // Set up memory warning notification
        NotificationCenter.default.addObserver(
            self,
            selector: #selector(handleMemoryWarning),
            name: UIApplication.didReceiveMemoryWarningNotification,
            object: nil
        )
        
        return true
    }
    
    @objc func handleMemoryWarning() {
        print("⚠️ SYSTEM MEMORY WARNING: Performing cleanup")
        
        // Force cleanup on all managers
        MediaWebViewCache.shared.forceCleanup()
        AnimationManager.shared.forceCleanupAllResources()
        VideoPreloader.shared.cleanup()
        VideoCreationManager.shared.cleanup()
        SoundEffectsManager.shared.cleanup()
        HapticsManager.shared.cleanup()
        
        // Notify the current game view model if available
        let navigationCoordinator = NavigationCoordinator.shared
        if let currentViewModel = navigationCoordinator.currentGameViewModel {
            // currentViewModel.handleMemoryWarning()
        }
        
        // Force garbage collection if available
        #if DEBUG
        print("⚠️ SYSTEM MEMORY WARNING: Requesting memory cleanup")
        #endif
        
        print("⚠️ SYSTEM MEMORY WARNING: Cleanup complete")
    }

    func applicationWillResignActive(_ application: UIApplication) {
        // Sent when the application is about to move from active to inactive state. This can occur for certain types of temporary interruptions (such as an incoming phone call or SMS message) or when the user quits the application and it begins the transition to the background state.
        // Use this method to pause ongoing tasks, disable timers, and invalidate graphics rendering callbacks. Games should use this method to pause the game.
        
        // Gracefully handle video players
        MediaWebViewCache.shared.handleAppWillResignActive()
    }

    func applicationDidEnterBackground(_ application: UIApplication) {
        // Use this method to release shared resources, save user data, invalidate timers, and store enough application state information to restore your application to its current state in case it is terminated later.
        
        // Gracefully handle video players
        MediaWebViewCache.shared.handleAppWillResignActive()
    }

    func applicationWillEnterForeground(_ application: UIApplication) {
        // Called as part of the transition from the background to the active state; here you can undo many of the changes made on entering the background.
    }

    func applicationDidBecomeActive(_ application: UIApplication) {
        // Restart any tasks that were paused (or not yet started) while the application was inactive. If the application was previously in the background, optionally refresh the user interface.
        
        // Resume background videos
        MediaWebViewCache.shared.handleAppDidBecomeActive()
    }
    
    deinit {
        // Remove notification observer
        NotificationCenter.default.removeObserver(self)
    }
}


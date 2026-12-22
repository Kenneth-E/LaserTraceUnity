import Foundation
import SwiftUI

class SettingsManager: ObservableObject {
    static let shared = SettingsManager()
    
    @Published var animationsEnabled: Bool {
        didSet {
            UserDefaults.standard.set(animationsEnabled, forKey: "animationsEnabled")
        }
    }
    
    @Published var laserOnlyMode: Bool {
        didSet {
            UserDefaults.standard.set(laserOnlyMode, forKey: "laserOnlyMode")
        }
    }
    
    @Published var volume: Double {
        didSet {
            UserDefaults.standard.set(volume, forKey: "volume")
        }
    }
    
    @Published var debugModeEnabled: Bool {
        didSet {
            UserDefaults.standard.set(debugModeEnabled, forKey: "debugModeEnabled")
        }
    }
    
    @Published var debugOverlaysEnabled: Bool {
        didSet {
            UserDefaults.standard.set(debugOverlaysEnabled, forKey: "debugOverlaysEnabled")
        }
    }
    
    @Published var synthDebugEnabled: Bool {
        didSet {
            UserDefaults.standard.set(synthDebugEnabled, forKey: "synthDebugEnabled")
        }
    }
    
    @Published var hapticsDebugEnabled: Bool {
        didSet {
            UserDefaults.standard.set(hapticsDebugEnabled, forKey: "hapticsDebugEnabled")
        }
    }
    
    @Published var unlockAllLevels: Bool {
        didSet {
            UserDefaults.standard.set(unlockAllLevels, forKey: "unlockAllLevels")
        }
    }
    
    private init() {
        // Load saved settings or use defaults
        self.animationsEnabled = UserDefaults.standard.object(forKey: "animationsEnabled") as? Bool ?? false
        self.laserOnlyMode = UserDefaults.standard.object(forKey: "laserOnlyMode") as? Bool ?? true
        self.volume = UserDefaults.standard.object(forKey: "volume") as? Double ?? 0.5
        self.debugModeEnabled = UserDefaults.standard.object(forKey: "debugModeEnabled") as? Bool ?? false
        self.debugOverlaysEnabled = UserDefaults.standard.object(forKey: "debugOverlaysEnabled") as? Bool ?? false
        self.synthDebugEnabled = UserDefaults.standard.object(forKey: "synthDebugEnabled") as? Bool ?? false
        self.hapticsDebugEnabled = UserDefaults.standard.object(forKey: "hapticsDebugEnabled") as? Bool ?? false
        self.unlockAllLevels = UserDefaults.standard.object(forKey: "unlockAllLevels") as? Bool ?? false
    }
    
    func resetToDefaults() {
        animationsEnabled = false
        laserOnlyMode = true
        volume = 0.5
        debugModeEnabled = false
        debugOverlaysEnabled = false
        synthDebugEnabled = false
        hapticsDebugEnabled = false
        unlockAllLevels = false
    }
} 
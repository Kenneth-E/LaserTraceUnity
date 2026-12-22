import Foundation
import UIKit

class HapticsManager {
    static let shared = HapticsManager()
    
    private let lightImpactFeedback = UIImpactFeedbackGenerator(style: .light)
    private let mediumImpactFeedback = UIImpactFeedbackGenerator(style: .medium)
    private let heavyImpactFeedback = UIImpactFeedbackGenerator(style: .heavy)
    private let selectionFeedback = UISelectionFeedbackGenerator()
    private let notificationFeedback = UINotificationFeedbackGenerator()
    private let settingsManager = SettingsManager.shared
    
    private init() {
        // Prepare feedback generators for immediate use
        lightImpactFeedback.prepare()
        mediumImpactFeedback.prepare()
        heavyImpactFeedback.prepare()
        selectionFeedback.prepare()
        notificationFeedback.prepare()
    }
    
    // MARK: - Cell Interaction Haptics
    
    func cellTapped() {
        lightImpactFeedback.impactOccurred()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Light haptic feedback for cell tap")
        }
    }
    
    func cellSelected() {
        selectionFeedback.selectionChanged()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Selection haptic feedback for cell selection")
        }
    }
    
    func cellDeselected() {
        lightImpactFeedback.impactOccurred()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Light haptic feedback for cell deselection")
        }
    }
    
    // MARK: - Laser Animation Haptics
    
    func laserHitCell(cellType: Int) {
        // Different haptic feedback based on cell type
        switch cellType {
        case 0: // Empty cell - no haptic
            break
        case 1, 2: // Entry/Exit cells
            lightImpactFeedback.impactOccurred()
        case 3, 4, 5: // Bumper, Tunnel, Rotator
            mediumImpactFeedback.impactOccurred()
        case 6: // Teleporter
            heavyImpactFeedback.impactOccurred()
        case 7, 8: // ActivatedBumper, DirectionalBumper
            mediumImpactFeedback.impactOccurred()
        case 9: // RotatorButton
            lightImpactFeedback.impactOccurred()
        case 10: // Splitter
            heavyImpactFeedback.impactOccurred()
        default:
            lightImpactFeedback.impactOccurred()
        }
        
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Haptic feedback for laser hitting cell type \(cellType)")
        }
    }
    
    // MARK: - Game State Haptics
    
    func answerCorrect() {
        notificationFeedback.notificationOccurred(.success)
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Success haptic feedback for correct answer")
        }
    }
    
    func answerIncorrect() {
        notificationFeedback.notificationOccurred(.error)
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Error haptic feedback for incorrect answer")
        }
    }
    
    func levelComplete() {
        notificationFeedback.notificationOccurred(.success)
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Success haptic feedback for level completion")
        }
    }
    
    func gameOver() {
        notificationFeedback.notificationOccurred(.error)
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Error haptic feedback for game over")
        }
    }
    
    // MARK: - UI Interaction Haptics
    
    func buttonPressed() {
        lightImpactFeedback.impactOccurred()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Light haptic feedback for button press")
        }
    }
    
    func confirmSelection() {
        mediumImpactFeedback.impactOccurred()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Medium haptic feedback for confirm selection")
        }
    }
    
    func cancelSelection() {
        lightImpactFeedback.impactOccurred()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Light haptic feedback for cancel selection")
        }
    }
    
    // MARK: - Transition Haptics
    
    func levelTransition() {
        mediumImpactFeedback.impactOccurred()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Medium haptic feedback for level transition")
        }
    }
    
    func sublevelTransition() {
        lightImpactFeedback.impactOccurred()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Light haptic feedback for sublevel transition")
        }
    }
    
    // MARK: - Challenge Mode Haptics
    
    func timeWarning() {
        heavyImpactFeedback.impactOccurred()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Heavy haptic feedback for time warning")
        }
    }
    
    func challengeLevelComplete() {
        notificationFeedback.notificationOccurred(.success)
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Success haptic feedback for challenge level completion")
        }
    }
    
    // MARK: - Utility Methods
    
    func prepareAllHaptics() {
        lightImpactFeedback.prepare()
        mediumImpactFeedback.prepare()
        heavyImpactFeedback.prepare()
        selectionFeedback.prepare()
        notificationFeedback.prepare()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Prepared all haptic feedback generators")
        }
    }
    
    func cleanup() {
        // Haptic generators don't need explicit cleanup, but we can reset them
        lightImpactFeedback.prepare()
        mediumImpactFeedback.prepare()
        heavyImpactFeedback.prepare()
        selectionFeedback.prepare()
        notificationFeedback.prepare()
        if settingsManager.hapticsDebugEnabled {
            print("DEBUG: Cleaned up haptic feedback generators")
        }
    }
} 
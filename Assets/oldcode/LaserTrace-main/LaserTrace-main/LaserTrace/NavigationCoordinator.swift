import SwiftUI

enum ViewType {
    case mainMenu
    case challengeMode
    case gameOver
    case levelEnd
    case howToPlay
    case levelSelection
    case manualGame
    case game
}

class NavigationCoordinator: ObservableObject {
    static let shared = NavigationCoordinator()
    @Published var currentView: ViewType = .mainMenu
    
    // Store reference to current game view model for memory warning handling
    public weak var currentGameViewModel: UnifiedGameViewModel?
    
    private init() {}
    
    func setCurrentGameViewModel(_ viewModel: UnifiedGameViewModel?) {
        currentGameViewModel = viewModel
    }
    
    func navigate(to view: ViewType) {
        // Stop animations when navigating away from game
        if currentView == .game && view != .game {
            print("DEBUG: Navigating away - cleaning up animations")
            AnimationManager.shared.cleanup()
            
            // Also force cleanup through the shared instance
            DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) {
                print("DEBUG: Delayed cleanup")
                AnimationManager.shared.cleanup()
            }
        }
        currentView = view
    }
    
    func forceCleanupAnimations() {
        print("DEBUG: Force cleanup all animations")
        AnimationManager.shared.cleanup()
        
        // Also force cleanup through the shared instance
        DispatchQueue.main.asyncAfter(deadline: .now() + 0.1) {
            print("DEBUG: Delayed force cleanup")
            AnimationManager.shared.cleanup()
        }
    }
} 

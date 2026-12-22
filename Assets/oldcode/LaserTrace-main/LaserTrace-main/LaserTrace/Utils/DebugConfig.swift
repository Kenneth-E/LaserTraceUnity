import Foundation

class DebugConfig {
    static let shared = DebugConfig()
    
    // Debug flags - set to false for production
    var isFrontendDebugEnabled: Bool = false
    var isBackendDebugEnabled: Bool = false
    
    // Production flag - set to true for production builds
    var isProductionBuild: Bool = false
    
    // Debug categories
    var enabledCategories: Set<DebugCategory> = []
    
    // Performance tracking
    private var debugPrintCount: Int = 0
    private let maxDebugPrints = 1000 // Limit debug prints to prevent spam
    
    private init() {
        // Auto-detect production build
        #if DEBUG
        isProductionBuild = false
        #else
        isProductionBuild = true
        #endif
    }
    
    func log(_ message: String, category: DebugCategory, isFrontend: Bool = true) {
        // Skip logging in production builds
        guard !isProductionBuild else { return }
        
        // Limit debug prints to prevent spam
        guard debugPrintCount < maxDebugPrints else { return }
        
        let shouldLog = (isFrontend && isFrontendDebugEnabled) || (!isFrontend && isBackendDebugEnabled)
        if shouldLog && enabledCategories.contains(category) {
            print("[\(category.rawValue)] \(message)")
            debugPrintCount += 1
        }
    }
    
    // Quick debug print that respects production settings
    func debugPrint(_ message: String, file: String = #file, function: String = #function, line: Int = #line) {
        guard !isProductionBuild else { return }
        guard debugPrintCount < maxDebugPrints else { return }
        
        let fileName = URL(fileURLWithPath: file).lastPathComponent
        print("DEBUG [\(fileName):\(line)] \(message)")
        debugPrintCount += 1
    }
    
    // Reset debug print counter (call this periodically)
    func resetDebugPrintCounter() {
        debugPrintCount = 0
    }
    
    // Enable/disable all debug output
    func enableAllDebug() {
        isFrontendDebugEnabled = true
        isBackendDebugEnabled = true
        enabledCategories = Set(DebugCategory.allCases)
    }
    
    func disableAllDebug() {
        isFrontendDebugEnabled = false
        isBackendDebugEnabled = false
        enabledCategories.removeAll()
    }
    
    func cleanup() {
        enabledCategories.removeAll()
        debugPrintCount = 0
        print("DEBUG: Cleaned up DebugConfig")
    }
    
    deinit {
        cleanup()
    }
}

enum DebugCategory: String, CaseIterable {
    case gameFlow = "GameFlow"
    case gridGeneration = "GridGeneration"
    case pathFinding = "PathFinding"
    case userInteraction = "UserInteraction"
    case animation = "Animation"
    case stateManagement = "StateManagement"
    case fileIO = "FileIO"
    case performance = "Performance"
} 
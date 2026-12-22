import Foundation
import UIKit
import WebKit
import AVKit

// MARK: - Memory Allocation Tracking
class MemoryTracker {
    static let shared = MemoryTracker()
    
    // MARK: - Memory Categories
    enum MemoryCategory: String, CaseIterable {
        case videoPlayers = "Video Players"
        case webViews = "Web Views"
        case playerLayers = "Player Layers"
        case audioPlayers = "Audio Players"
        case gridData = "Grid Data"
        case animationStates = "Animation States"
        case cachedData = "Cached Data"
        case imageAssets = "Image Assets"
        case videoAssets = "Video Assets"
        case backgroundVideos = "Background Videos"
        case hapticEngines = "Haptic Engines"
        case timers = "Timers"
        case dispatchWorkItems = "Dispatch Work Items"
        case observers = "Observers"
        case singletons = "Singletons"
        case viewModels = "View Models"
        case uiElements = "UI Elements"
        case systemMemory = "System Memory"
        case other = "Other"
    }
    
    // MARK: - Memory Allocation Structure
    struct MemoryAllocation {
        let category: MemoryCategory
        let description: String
        let estimatedSize: Int // in bytes
        let objectCount: Int
        let timestamp: Date
        let stackTrace: String?
    }
    
    // MARK: - Properties
    private var allocations: [MemoryAllocation] = []
    private var categoryTotals: [MemoryCategory: Int] = [:]
    private var objectCounts: [MemoryCategory: Int] = [:]
    private var isTracking = false
    
    // MARK: - Initialization
    private init() {}
    
    // MARK: - Public Interface
    func startTracking() {
        isTracking = true
        allocations.removeAll()
        categoryTotals.removeAll()
        objectCounts.removeAll()
        print("🧠 MEMORY TRACKING: Started")
    }
    
    func stopTracking() {
        isTracking = false
        print("🧠 MEMORY TRACKING: Stopped")
    }
    
    func trackAllocation(category: MemoryCategory, description: String, estimatedSize: Int, objectCount: Int = 1, stackTrace: String? = nil) {
        guard isTracking else { return }
        
        let allocation = MemoryAllocation(
            category: category,
            description: description,
            estimatedSize: estimatedSize,
            objectCount: objectCount,
            timestamp: Date(),
            stackTrace: stackTrace
        )
        
        allocations.append(allocation)
        
        // Update totals
        categoryTotals[category, default: 0] += estimatedSize
        objectCounts[category, default: 0] += objectCount
        
        print("🧠 ALLOCATION: \(category.rawValue) - \(description) (\(estimatedSize) bytes, \(objectCount) objects)")
    }
    
    func trackDeallocation(category: MemoryCategory, description: String, estimatedSize: Int, objectCount: Int = 1) {
        print("🔍 DEBUG: trackDeallocation called - isTracking: \(isTracking), category: \(category.rawValue), description: \(description)")
        guard isTracking else { 
            print("🔍 DEBUG: Memory tracking is disabled, skipping deallocation")
            return 
        }
        
        // Update totals
        categoryTotals[category, default: 0] -= estimatedSize
        objectCounts[category, default: 0] -= objectCount
        
        print("🧠 DEALLOCATION: \(category.rawValue) - \(description) (-\(estimatedSize) bytes, -\(objectCount) objects)")
    }
    
    // MARK: - Anonymous VM Tracking
    func trackAnonymousVMAllocation(source: String, estimatedSize: Int, details: String = "") {
        guard isTracking else { return }
        
        print("🌐 ANONYMOUS VM ALLOCATION: \(source) (\(estimatedSize) bytes) - \(details)")
        
        // Track in a special category
        trackAllocation(
            category: .other,
            description: "Anonymous VM: \(source)",
            estimatedSize: estimatedSize
        )
        
        // Monitor anonymous VM memory and trigger cleanup if needed
        monitorAnonymousVMMemory()
    }
    
    func trackAnonymousVMDeallocation(source: String, estimatedSize: Int, details: String = "") {
        guard isTracking else { return }
        
        print("🌐 ANONYMOUS VM DEALLOCATION: \(source) (-\(estimatedSize) bytes) - \(details)")
        
        // Track in a special category
        trackDeallocation(
            category: .other,
            description: "Anonymous VM: \(source)",
            estimatedSize: estimatedSize
        )
    }
    
    func getAnonymousVMReport() -> String {
        let anonymousAllocations = allocations.filter { $0.description.contains("Anonymous VM") }
        var report = "🌐 ANONYMOUS VM ALLOCATIONS\n"
        report += "==========================\n\n"
        
        for allocation in anonymousAllocations {
            report += "• \(allocation.description): \(allocation.estimatedSize) bytes\n"
        }
        
        return report
    }
    
    // MARK: - Real-Time Memory Monitoring
    func monitorAnonymousVMMemory() {
        let anonymousAllocations = allocations.filter { $0.description.contains("Anonymous VM") }
        let totalAnonymousVM = anonymousAllocations.reduce(0) { $0 + $1.estimatedSize }
        
        // Check if anonymous VM exceeds threshold (50MB)
        let threshold = 50 * 1024 * 1024 // 50MB
        if totalAnonymousVM > threshold {
            print("⚠️ ANONYMOUS VM WARNING: \(totalAnonymousVM / (1024 * 1024)) MB exceeds threshold of \(threshold / (1024 * 1024)) MB")
            print("   - Triggering aggressive cleanup")
            
            // Trigger aggressive cleanup
            triggerAggressiveCleanup()
        }
    }
    
    private func triggerAggressiveCleanup() {
        print("🧹 TRIGGERING AGGRESSIVE CLEANUP DUE TO HIGH ANONYMOUS VM")
        
        // Defer cleanup to avoid publishing changes during view updates
        DispatchQueue.main.async {
            // Use gentle cleanup to preserve animations
            // MediaWebViewCache.shared.gentleCleanup()
            AnimationManager.shared.forceCleanupAllResources()
            VideoPreloader.shared.cleanup()
            VideoCreationManager.shared.cleanup()
            HapticsManager.shared.cleanup()
            
            // Don't clear all caches aggressively - let them be cleaned up gradually
            print("🧹 AGGRESSIVE CLEANUP COMPLETE")
        }
    }
    
    // MARK: - Memory Analysis
    func getMemoryReport() -> String {
        var report = "🧠 MEMORY TRACKING REPORT\n"
        report += "========================\n\n"
        
        let totalMemory = categoryTotals.values.reduce(0, +)
        let totalObjects = objectCounts.values.reduce(0, +)
        
        report += "TOTAL MEMORY: \(formatBytes(totalMemory))\n"
        report += "TOTAL OBJECTS: \(totalObjects)\n\n"
        
        // Sort categories by memory usage
        let sortedCategories = categoryTotals.sorted { $0.value > $1.value }
        
        for (category, memory) in sortedCategories {
            let objectCount = objectCounts[category] ?? 0
            let percentage = totalMemory > 0 ? Double(memory) / Double(totalMemory) * 100 : 0
            report += "\(category.rawValue):\n"
            report += "  Memory: \(formatBytes(memory)) (\(String(format: "%.1f", percentage))%)\n"
            report += "  Objects: \(objectCount)\n\n"
        }
        
        return report
    }
    
    func getDetailedReport() -> String {
        var report = getMemoryReport()
        report += "\nDETAILED ALLOCATIONS:\n"
        report += "===================\n\n"
        
        for allocation in allocations.suffix(50) { // Last 50 allocations
            report += "\(allocation.timestamp): \(allocation.category.rawValue) - \(allocation.description)\n"
            report += "  Size: \(formatBytes(allocation.estimatedSize)), Objects: \(allocation.objectCount)\n"
            if let stackTrace = allocation.stackTrace {
                report += "  Stack: \(stackTrace)\n"
            }
            report += "\n"
        }
        
        return report
    }
    
    // MARK: - Memory Leak Detection
    func detectMemoryLeaks() -> [String] {
        var leaks: [String] = []
        
        for category in MemoryCategory.allCases {
            let memory = categoryTotals[category] ?? 0
            let objects = objectCounts[category] ?? 0
            
            // Check for excessive memory usage
            if memory > getThresholdForCategory(category) {
                leaks.append("\(category.rawValue): Excessive memory usage (\(formatBytes(memory)))")
            }
            
            // Check for excessive object count
            if objects > getObjectThresholdForCategory(category) {
                leaks.append("\(category.rawValue): Too many objects (\(objects))")
            }
        }
        
        return leaks
    }
    
    // MARK: - Helper Methods
    private func formatBytes(_ bytes: Int) -> String {
        let formatter = ByteCountFormatter()
        formatter.allowedUnits = [.useKB, .useMB, .useGB]
        formatter.countStyle = .memory
        return formatter.string(fromByteCount: Int64(bytes))
    }
    
    private func getThresholdForCategory(_ category: MemoryCategory) -> Int {
        switch category {
        case .videoPlayers: return 50 * 1024 * 1024 // 50MB
        case .webViews: return 100 * 1024 * 1024 // 100MB
        case .playerLayers: return 20 * 1024 * 1024 // 20MB
        case .audioPlayers: return 10 * 1024 * 1024 // 10MB
        case .gridData: return 5 * 1024 * 1024 // 5MB
        case .animationStates: return 10 * 1024 * 1024 // 10MB
        case .cachedData: return 30 * 1024 * 1024 // 30MB
        case .imageAssets: return 20 * 1024 * 1024 // 20MB
        case .videoAssets: return 50 * 1024 * 1024 // 50MB
        case .backgroundVideos: return 20 * 1024 * 1024 // 20MB
        case .hapticEngines: return 1 * 1024 * 1024 // 1MB
        case .timers: return 1 * 1024 * 1024 // 1MB
        case .dispatchWorkItems: return 1 * 1024 * 1024 // 1MB
        case .observers: return 1 * 1024 * 1024 // 1MB
        case .singletons: return 5 * 1024 * 1024 // 5MB
        case .viewModels: return 10 * 1024 * 1024 // 10MB
        case .uiElements: return 20 * 1024 * 1024 // 20MB
        case .systemMemory: return 100 * 1024 * 1024 // 100MB
        case .other: return 50 * 1024 * 1024 // 50MB
        }
    }
    
    private func getObjectThresholdForCategory(_ category: MemoryCategory) -> Int {
        switch category {
        case .videoPlayers: return 20
        case .webViews: return 30
        case .playerLayers: return 20
        case .audioPlayers: return 10
        case .gridData: return 5
        case .animationStates: return 100
        case .cachedData: return 200
        case .imageAssets: return 50
        case .videoAssets: return 30
        case .backgroundVideos: return 5
        case .hapticEngines: return 5
        case .timers: return 20
        case .dispatchWorkItems: return 50
        case .observers: return 100
        case .singletons: return 20
        case .viewModels: return 5
        case .uiElements: return 100
        case .systemMemory: return 1000
        case .other: return 500
        }
    }
    
    // MARK: - Real-time Memory Monitoring
    func getCurrentMemoryUsage() -> Int {
        var info = mach_task_basic_info()
        var count = mach_msg_type_number_t(MemoryLayout<mach_task_basic_info>.size)/4
        
        let kerr: kern_return_t = withUnsafeMutablePointer(to: &info) {
            $0.withMemoryRebound(to: integer_t.self, capacity: 1) {
                task_info(mach_task_self_,
                         task_flavor_t(MACH_TASK_BASIC_INFO),
                         $0,
                         &count)
            }
        }
        
        if kerr == KERN_SUCCESS {
            return Int(info.resident_size)
        } else {
            return 0
        }
    }
    
    func getMemoryPressure() -> String {
        let memory = getCurrentMemoryUsage()
        let mb = memory / (1024 * 1024)
        
        switch mb {
        case 0..<50: return "Low"
        case 50..<100: return "Medium"
        case 100..<200: return "High"
        default: return "Critical"
        }
    }
} 

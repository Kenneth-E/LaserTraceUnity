import SwiftUI
import Foundation

struct LevelSelectionView: View {
    @ObservedObject var navigationCoordinator: NavigationCoordinator
    @ObservedObject var viewModel: UnifiedGameViewModel
    @State private var currentSet = 0
    
    private let columns = [
        GridItem(.flexible()),
        GridItem(.flexible()),
        GridItem(.flexible())
    ]
    
    private let levelsPerSet = 5
    private let totalLevels = 24
    private let starsRequiredPerSet = 10 // Stars required to unlock next set
    
    // Calculate total number of sets
    private var totalSets: Int {
        (totalLevels + levelsPerSet - 1) / levelsPerSet // Ceiling division
    }
    
    // Cache the level ranges for each set
    private var levelSets: [[Int]] {
        var sets: [[Int]] = []
        for setIndex in 0..<totalSets {
            let startLevel = setIndex * levelsPerSet + 1
            let endLevel = min(startLevel + levelsPerSet - 1, totalLevels)
            sets.append(Array(startLevel...endLevel))
        }
        return sets
    }
    
    // Calculate total stars earned in a set
    private func getTotalStarsForSet(_ setIndex: Int) -> Int {
        guard setIndex < levelSets.count else { return 0 }
        let levels = levelSets[setIndex]
        let starResults = viewModel.getStarsForLevels(levels)
        return levels.reduce(0) { $0 + (starResults[$1] ?? 0) }
    }
    
    // Check if a set is unlocked
    private func isSetUnlocked(_ setIndex: Int) -> Bool {
        // If unlock all levels debug option is enabled, unlock all sets
        if SettingsManager.shared.unlockAllLevels {
            return true
        }
        
        if setIndex == 0 {
            return true // First set is always unlocked
        }
        
        // Check if previous set has enough stars
        let previousSetStars = getTotalStarsForSet(setIndex - 1)
        return previousSetStars >= starsRequiredPerSet
    }
    
    // Pre-calculate level data to prevent repeated computations
    private var currentLevelData: [LevelData] {
        guard currentSet < levelSets.count else { return [] }
        let currentLevels = levelSets[currentSet]
        let setUnlocked = isSetUnlocked(currentSet)
        
        // Use batch calculation to prevent individual calls
        let starResults = viewModel.getStarsForLevels(currentLevels)
        
        return currentLevels.map { level in
            let stars = starResults[level] ?? 0
            // Level is locked if:
            // 1. The set is locked, OR
            // 2. It's beyond the highest unlocked level (unless it's the first level of an unlocked set)
            let isFirstLevelInSet = level == currentLevels.first!
            let isLocked = !setUnlocked || (!isFirstLevelInSet && level > viewModel.highestUnlockedLevel)
            
            return LevelData(
                level: level,
                stars: stars,
                isLocked: isLocked
            )
        }
    }
    
    var body: some View {
        ZStack {
            // Background removed - using solid color instead
            Color.black
                .edgesIgnoringSafeArea(.all)
            
            VStack {
                Text("Select Level")
                    .font(.custom("VCR OSD Mono", size: 36))
                    .foregroundColor(.yellow)
                    .shadow(color: .orange, radius: 2, x: 0, y: 0)
                    .padding(.top, 50)
                
                // Set indicator with star requirement
                VStack(spacing: 5) {
                    Text("Set \(currentSet + 1) of \(totalSets)")
                        .font(.custom("VCR OSD Mono", size: 24))
                        .foregroundColor(.yellow)
                        .shadow(color: .orange, radius: 2, x: 0, y: 0)
                    
                    if currentSet > 0 {
                        let previousSetStars = getTotalStarsForSet(currentSet - 1)
                        let starsNeeded = starsRequiredPerSet - previousSetStars
                        if starsNeeded > 0 {
                            Text("Need \(starsNeeded) more stars from Set \(currentSet) to unlock")
                                .font(.custom("VCR OSD Mono", size: 16))
                                .foregroundColor(.orange)
                                .shadow(color: .red, radius: 1, x: 0, y: 0)
                        }
                    }
                    
                    // Show total stars for current set
                    let currentSetStars = getTotalStarsForSet(currentSet)
                    Text("Stars: \(currentSetStars)/\(levelsPerSet * 3)")
                        .font(.custom("VCR OSD Mono", size: 18))
                        .foregroundColor(.yellow)
                        .shadow(color: .orange, radius: 1, x: 0, y: 0)
                }
                .padding(.top, 10)
                
                ScrollView {
                    LazyVGrid(columns: columns, spacing: 20) {
                        ForEach(currentLevelData, id: \.level) { levelData in
                            LevelButtonView(
                                level: levelData.level,
                                stars: levelData.stars,
                                isLocked: levelData.isLocked,
                                onLevelSelected: { selectedLevel in
                                    // Use a more stable approach to prevent recursion
                                    DispatchQueue.main.async {
                                        viewModel.currentLevelIndex = selectedLevel
                                        viewModel.currentSubLevelIndex = 0
                                        viewModel.startGame()
                                        navigationCoordinator.navigate(to: .game)
                                    }
                                }
                            )
                        }
                    }
                    .padding()
                }
                
                // Set navigation buttons
                ScrollView(.horizontal, showsIndicators: false) {
                    HStack(spacing: 10) {
                        ForEach(0..<totalSets, id: \.self) { setIndex in
                            let setUnlocked = isSetUnlocked(setIndex)
                            let setStars = getTotalStarsForSet(setIndex)
                            
                            Button(action: { 
                                withAnimation(.easeInOut(duration: 0.3)) {
                                    currentSet = setIndex
                                }
                            }) {
                                VStack(spacing: 4) {
                                    Text("Set \(setIndex + 1)")
                                        .font(.custom("VCR OSD Mono", size: 16))
                                        .foregroundColor(.white)
                                    
                                    if setUnlocked {
                                        Text("\(setStars)★")
                                            .font(.custom("VCR OSD Mono", size: 12))
                                            .foregroundColor(.yellow)
                                    } else {
                                        Image(systemName: "lock.fill")
                                            .font(.system(size: 12))
                                            .foregroundColor(.gray)
                                    }
                                }
                                .padding(.horizontal, 12)
                                .padding(.vertical, 8)
                                .background(
                                    RoundedRectangle(cornerRadius: 8)
                                        .fill(currentSet == setIndex ? Color.blue : (setUnlocked ? Color.gray.opacity(0.5) : Color.gray.opacity(0.3)))
                                        .shadow(color: .black, radius: 2)
                                        .overlay(
                                            RoundedRectangle(cornerRadius: 8)
                                                .stroke(currentSet == setIndex ? Color.white : Color.gray, lineWidth: 2)
                                        )
                                )
                            }
                            .disabled(!setUnlocked && setIndex != currentSet)
                        }
                    }
                    .padding(.horizontal)
                }
                .padding(.vertical, 10)
                
                Button("Back to Main Menu") {
                    navigationCoordinator.navigate(to: .mainMenu)
                }
                .font(.custom("VCR OSD Mono", size: 20))
                .foregroundColor(.white)
                .padding()
                .background(
                    RoundedRectangle(cornerRadius: 10)
                        .fill(Color.red)
                        .shadow(color: .black, radius: 2)
                        .overlay(
                            RoundedRectangle(cornerRadius: 10)
                                .stroke(Color.white, lineWidth: 2)
                        )
                )
                .padding(.bottom, 30)
            }
        }
        .onAppear {
            // Clear star cache to ensure fresh data
            viewModel.clearStarCache()
        }
    }
}

// Data structure to hold level information
struct LevelData {
    let level: Int
    let stars: Int
    let isLocked: Bool
}

// Separate view to reduce reactive dependencies
struct LevelButtonView: View {
    let level: Int
    let stars: Int
    let isLocked: Bool
    let onLevelSelected: (Int) -> Void
    
    var body: some View {
        Button(action: { 
            onLevelSelected(level)
        }) {
            VStack {
                if isLocked {
                    Image(systemName: "lock.fill")
                        .font(.system(size: 24))
                        .foregroundColor(.gray)
                } else {
                    Text("\(level)")
                        .font(.custom("VCR OSD Mono", size: 24))
                        .foregroundColor(.white)
                    
                    HStack(spacing: 2) {
                        ForEach(0..<3) { index in
                            Image(systemName: index < stars ? "star.fill" : "star")
                                .font(.system(size: 12))
                                .foregroundColor(index < stars ? .yellow : .gray)
                        }
                    }
                }
            }
            .frame(width: 80, height: 80)
            .background(isLocked ? Color.gray.opacity(0.5) : Color.blue.opacity(0.5))
            .cornerRadius(10)
        }
        .disabled(isLocked)
    }
} 

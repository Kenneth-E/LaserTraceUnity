import Foundation
import AVFoundation
import SwiftUI
import Combine

class SoundEffectsManager: ObservableObject {
    static let shared = SoundEffectsManager()
    
    private var audioPlayers: [String: AVAudioPlayer] = [:]
    private var currentNoteIndex = 0
    private let settingsManager = SettingsManager.shared
    private var lastPlayedPositions: [String: Date] = [:]
    private var volumeCancellable: AnyCancellable?
    
    // Synth notes in ascending pitch order
    private let synthNotes = [
        "C3_Synth",
        "C3_Sharp_Synth", 
        "D3_Synth",
        "D3_Sharp_Synth",
        "E3_Synth",
        "F3_Synth",
        "F3_Sharp_Synth",
        "G3_Synth",
        "G3_Sharp_Synth",
        "A3_Synth",
        "A3_Sharp_Synth",
        "B3_Synth",
        "C4_Synth"
    ]
    
    private init() {
        preloadSynthNotes()
        setupVolumeObserver()
    }
    
    private func setupVolumeObserver() {
        // Observe volume changes and update all audio players
        volumeCancellable = settingsManager.$volume
            .sink { [weak self] newVolume in
                self?.updateAllPlayersVolume(to: newVolume)
            }
        // Set initial volume
        updateAllPlayersVolume(to: settingsManager.volume)
    }
    
    private func updateAllPlayersVolume(to volume: Double) {
        for player in audioPlayers.values {
            player.volume = Float(volume)
        }
    }
    
    private func preloadSynthNotes() {
        for note in synthNotes {
            if let url = Bundle.main.url(forResource: note, withExtension: "mp3") {
                do {
                    let player = try AVAudioPlayer(contentsOf: url)
                    player.prepareToPlay()
                    player.volume = Float(settingsManager.volume)
                    audioPlayers[note] = player
                } catch {
                    if settingsManager.synthDebugEnabled {
                        print("DEBUG: Failed to load synth note \(note): \(error)")
                    }
                }
            } else {
                if settingsManager.synthDebugEnabled {
                    print("DEBUG: Could not find synth note file: \(note)")
                }
            }
        }
        if settingsManager.synthDebugEnabled {
            print("DEBUG: Loaded \(audioPlayers.count) synth notes")
        }
    }
    
    func playSynthNoteForCell(at position: Position, cellType: Int) {
        // Play sounds for non-empty cells during laser animations
        // This function is only called for non-empty cells (not EMPTY or INBALLPATH)
        
        // Check if we've played a sound for this position recently (within 0.5 seconds)
        let positionKey = "\(position.row),\(position.col)"
        if let lastPlayed = lastPlayedPositions[positionKey],
           Date().timeIntervalSince(lastPlayed) < 0.5 {
            if settingsManager.synthDebugEnabled {
                print("DEBUG: Skipping synth note for position \(positionKey) - too soon since last play")
            }
            return
        }
        
        // Get the next note in sequence
        let noteIndex = currentNoteIndex % synthNotes.count
        let noteName = synthNotes[noteIndex]
        
        if let player = audioPlayers[noteName] {
            // Reset player to beginning and play
            player.currentTime = 0
            player.volume = Float(settingsManager.volume)
            player.play()
            
            // Record that we played a sound for this position
            lastPlayedPositions[positionKey] = Date()
            
            if settingsManager.synthDebugEnabled {
                print("DEBUG: Playing synth note \(noteName) for cell type \(cellType) at position (\(position.row), \(position.col))")
            }
            
            // Move to next note for next cell
            currentNoteIndex += 1
        } else {
            if settingsManager.synthDebugEnabled {
                print("DEBUG: Could not find audio player for note: \(noteName)")
            }
        }
    }
    
    func resetNoteSequence() {
        currentNoteIndex = 0
        lastPlayedPositions.removeAll()
        if settingsManager.synthDebugEnabled {
            print("DEBUG: Reset synth note sequence and cleared position tracking")
        }
    }
    
    func playAnswerFeedbackSound(isCorrect: Bool) {
        let soundName = isCorrect ? "correct_answer" : "incorrect_answer"
        
        if let player = audioPlayers[soundName] {
            player.currentTime = 0
            player.volume = Float(settingsManager.volume)
            player.play()
            print("DEBUG: Playing \(soundName) sound effect")
        } else {
            // Fallback to synth notes if specific sound not available
            let noteName = isCorrect ? "C4_Synth" : "C3_Synth"
            if let player = audioPlayers[noteName] {
                player.currentTime = 0
                player.volume = Float(settingsManager.volume)
                player.play()
                print("DEBUG: Playing fallback \(noteName) for \(soundName)")
            }
        }
    }
    
    func stopAllSounds() {
        for player in audioPlayers.values {
            player.stop()
        }
        lastPlayedPositions.removeAll()
        if settingsManager.synthDebugEnabled {
            print("DEBUG: Stopped all synth sounds and cleared position tracking")
        }
    }
    
    func cleanup() {
        stopAllSounds()
        audioPlayers.removeAll()
        lastPlayedPositions.removeAll()
        volumeCancellable?.cancel()
        volumeCancellable = nil
        if settingsManager.synthDebugEnabled {
            print("DEBUG: Cleaned up SoundEffectsManager")
        }
    }
    
    deinit {
        cleanup()
    }
} 
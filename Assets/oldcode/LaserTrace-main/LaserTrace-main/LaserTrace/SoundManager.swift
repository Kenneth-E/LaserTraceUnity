import AVFoundation

class SoundManager {
    static let shared = SoundManager()
    private var audioPlayer: AVAudioPlayer?
    private let settingsManager = SettingsManager.shared

    func playSound(for cellType: Int32) {
        let soundFileName: String

        switch cellType {
        // TODO: add sound files
        default:
            soundFileName = "default_sound"
        }

        if let url = Bundle.main.url(forResource: soundFileName, withExtension: "mp3") {
            do {
                audioPlayer = try AVAudioPlayer(contentsOf: url)
                audioPlayer?.volume = Float(settingsManager.volume)
                audioPlayer?.play()
            } catch {
                print("Error playing sound: \(error.localizedDescription)")
            }
        } else {
            print("Sound file not found: \(soundFileName)")
        }
    }
}

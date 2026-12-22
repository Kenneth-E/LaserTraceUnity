import SwiftUI

struct AnimationValidationView: View {
    @ObservedObject private var validator = AnimationFileValidator.shared
    @ObservedObject private var resizer = AnimationFileResizer.shared
    @State private var isValidationRunning = false
    @State private var showResizeOptions = false
    
    var body: some View {
        NavigationView {
            VStack {
                // Header
                VStack(spacing: 10) {
                    Text("Animation File Validator")
                        .font(.title)
                        .fontWeight(.bold)
                    
                    Text("Expected Size: 32x32 pixels")
                        .font(.subheadline)
                        .foregroundColor(.secondary)
                }
                .padding()
                
                // Action Buttons
                HStack(spacing: 15) {
                    Button(action: {
                        isValidationRunning = true
                        Task {
                            await runValidation()
                        }
                    }) {
                        HStack {
                            if isValidationRunning {
                                ProgressView()
                                    .scaleEffect(0.8)
                            } else {
                                Image(systemName: "checkmark.circle")
                            }
                            Text(isValidationRunning ? "Validating..." : "Validate")
                        }
                        .padding()
                        .frame(maxWidth: .infinity)
                        .background(Color.blue)
                        .foregroundColor(.white)
                        .cornerRadius(10)
                    }
                    .disabled(isValidationRunning)
                    
                    if !validator.getInvalidFiles().isEmpty {
                        Button(action: {
                            showResizeOptions = true
                        }) {
                            HStack {
                                Image(systemName: "arrow.clockwise")
                                Text("Resize")
                            }
                            .padding()
                            .frame(maxWidth: .infinity)
                            .background(Color.orange)
                            .foregroundColor(.white)
                            .cornerRadius(10)
                        }
                    }
                }
                .padding(.horizontal)
                
                // Resize Progress
                if resizer.isResizing {
                    VStack(spacing: 8) {
                        Text("Resizing: \(resizer.currentFile)")
                            .font(.caption)
                            .foregroundColor(.secondary)
                        
                        ProgressView(value: resizer.resizeProgress)
                            .progressViewStyle(LinearProgressViewStyle())
                        
                        Text("\(Int(resizer.resizeProgress * 100))%")
                            .font(.caption2)
                            .foregroundColor(.secondary)
                    }
                    .padding()
                    .background(Color.orange.opacity(0.1))
                    .cornerRadius(8)
                    .padding(.horizontal)
                }
                
                // Results
                if !validator.validationResults.isEmpty {
                    ScrollView {
                        LazyVStack(spacing: 15) {
                            // Summary
                            summarySection
                            
                            // Invalid Files
                            if !validator.getInvalidFiles().isEmpty {
                                invalidFilesSection
                            }
                            
                            // Valid Files
                            if !validator.getValidFiles().isEmpty {
                                validFilesSection
                            }
                        }
                        .padding()
                    }
                } else {
                    Spacer()
                    Text("Click 'Validate' to check animation dimensions")
                        .foregroundColor(.secondary)
                        .multilineTextAlignment(.center)
                    Spacer()
                }
            }
            .navigationTitle("File Validator")
            .navigationBarTitleDisplayMode(.inline)
            .actionSheet(isPresented: $showResizeOptions) {
                ActionSheet(
                    title: Text("Resize Options"),
                    message: Text("Choose how to resize invalid files"),
                    buttons: [
                        .default(Text("Resize All Invalid Files")) {
                            Task {
                                await resizer.resizeAllInvalidFiles()
                            }
                        },
                        .cancel()
                    ]
                )
            }
        }
    }
    
    private var summarySection: some View {
        VStack(alignment: .leading, spacing: 10) {
            Text("Summary")
                .font(.headline)
                .fontWeight(.bold)
            
            HStack {
                VStack {
                    Text("\(validator.getValidFiles().count)")
                        .font(.title2)
                        .fontWeight(.bold)
                        .foregroundColor(.green)
                    Text("Valid")
                        .font(.caption)
                        .foregroundColor(.secondary)
                }
                
                Spacer()
                
                VStack {
                    Text("\(validator.getInvalidFiles().count)")
                        .font(.title2)
                        .fontWeight(.bold)
                        .foregroundColor(.red)
                    Text("Invalid")
                        .font(.caption)
                        .foregroundColor(.secondary)
                }
                
                Spacer()
                
                VStack {
                    Text("\(validator.validationResults.count)")
                        .font(.title2)
                        .fontWeight(.bold)
                        .foregroundColor(.blue)
                    Text("Total")
                        .font(.caption)
                        .foregroundColor(.secondary)
                }
            }
            .padding()
            .background(Color.gray.opacity(0.1))
            .cornerRadius(10)
        }
    }
    
    private var invalidFilesSection: some View {
        VStack(alignment: .leading, spacing: 10) {
            Text("❌ Invalid Files")
                .font(.headline)
                .fontWeight(.bold)
                .foregroundColor(.red)
            
            ForEach(validator.getInvalidFiles(), id: \.fileName) { result in
                InvalidFileRow(result: result)
            }
        }
    }
    
    private var validFilesSection: some View {
        VStack(alignment: .leading, spacing: 10) {
            Text("✅ Valid Files")
                .font(.headline)
                .fontWeight(.bold)
                .foregroundColor(.green)
            
            LazyVGrid(columns: Array(repeating: GridItem(.flexible()), count: 2), spacing: 8) {
                ForEach(validator.getValidFiles(), id: \.fileName) { result in
                    ValidFileRow(result: result)
                }
            }
        }
    }
    
    private func runValidation() async {
        await validator.validateAllAnimationFiles()
        isValidationRunning = false
    }
}

struct InvalidFileRow: View {
    let result: AnimationFileValidator.ValidationResult
    
    var body: some View {
        VStack(alignment: .leading, spacing: 5) {
            Text(result.fileName)
                .font(.subheadline)
                .fontWeight(.medium)
            
            HStack {
                Text("Expected: \(Int(result.expectedSize.width))x\(Int(result.expectedSize.height))")
                    .font(.caption)
                    .foregroundColor(.green)
                
                Spacer()
                
                Text("Actual: \(Int(result.actualSize.width))x\(Int(result.actualSize.height))")
                    .font(.caption)
                    .foregroundColor(.red)
            }
            
            if let error = result.error {
                Text("Error: \(error)")
                    .font(.caption)
                    .foregroundColor(.red)
            }
            
            HStack {
                Text("Size: \(formatFileSize(result.fileSize))")
                    .font(.caption)
                    .foregroundColor(.secondary)
                
                Spacer()
                
                if let duration = result.duration {
                    Text("Duration: \(String(format: "%.2f", duration))s")
                        .font(.caption)
                        .foregroundColor(.secondary)
                }
            }
        }
        .padding()
        .background(Color.red.opacity(0.1))
        .cornerRadius(8)
    }
    
    private func formatFileSize(_ bytes: Int64) -> String {
        let formatter = ByteCountFormatter()
        formatter.allowedUnits = [.useKB, .useMB]
        formatter.countStyle = .file
        return formatter.string(fromByteCount: bytes)
    }
}

struct ValidFileRow: View {
    let result: AnimationFileValidator.ValidationResult
    
    var body: some View {
        VStack(alignment: .leading, spacing: 3) {
            Text(result.fileName)
                .font(.caption)
                .fontWeight(.medium)
                .lineLimit(1)
            
            Text("\(Int(result.actualSize.width))x\(Int(result.actualSize.height))")
                .font(.caption2)
                .foregroundColor(.green)
            
            if let duration = result.duration {
                Text("\(String(format: "%.1f", duration))s")
                    .font(.caption2)
                    .foregroundColor(.secondary)
            }
        }
        .padding(8)
        .frame(maxWidth: .infinity, alignment: .leading)
        .background(Color.green.opacity(0.1))
        .cornerRadius(6)
    }
} 
 
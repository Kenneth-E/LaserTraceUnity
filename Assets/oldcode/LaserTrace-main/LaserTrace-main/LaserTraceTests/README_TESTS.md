# Unit Tests for Laser Animation Orientation

This directory contains comprehensive unit tests for both frontend (Swift) and backend (C++) orientation logic.

## Test Files

### 1. `OrientationTests.swift`
Tests exit direction calculations for various cell types:
- **Bumpers** (DownRight, UpRight orientations)
- **Tunnels** (Horizontal, Vertical orientations)
- **Directional Bumpers** (TopLeft, TopRight, BottomLeft, BottomRight orientations)

These tests verify that the frontend exit direction calculations match the expected behavior from `DirectionMaps.h`.

### 2. `LaserAnimationRotationTests.swift`
Tests laser animation rotation calculations:
- **InBallPath** cells rotation based on entry direction
- **Bumper** cells rotation based on entry direction and orientation
- **Edge** cells rotation based on entry direction

These tests ensure that laser animations are rotated correctly to match the entry direction.

### 3. `LaserVideoNameTests.swift`
Tests laser video name selection:
- **Tunnel** animations (Pass vs Bump based on entry/exit direction)
- **Directional Bumper** animations (Pass vs Reflect based on entry/exit direction)

These tests verify that the correct animation video is selected based on whether the laser passes through or reflects.

### 4. `BackendDirectionTests.swift`
Reference tests documenting expected backend behavior from `DirectionMaps.h`. These serve as documentation of what the C++ backend should return.

## Running Tests

### In Xcode:
1. Open the project in Xcode
2. Press `Cmd+U` to run all tests
3. Or use `Cmd+Option+U` to run tests with coverage

### From Command Line:
```bash
xcodebuild test -scheme LaserTrace -destination 'platform=iOS Simulator,name=iPhone 15'
```

## Adding C++ Backend Tests

To add actual C++ unit tests for the backend:

1. **Create a C++ test file** (e.g., `GridTests.cpp`):
```cpp
#include <cassert>
#include "Grid.h"
#include "DirectionMaps.h"

void testBumperDownRightRightEntry() {
    // Create a test grid
    Grid grid(5, 1, 1, {GridCellType::Bumper});
    
    // Place bumper at position (2, 2) with DownRight orientation
    grid.gridCells[2][2].type = GridCellType::Bumper;
    grid.gridCells[2][2].orientation = Orientation::DownRight;
    
    // Test exit direction for Right entry
    Direction exitDir = grid.getExitDirection({2, 2}, Direction::Right);
    assert(exitDir == Direction::Down);
}
```

2. **Add to Xcode Test Target**:
   - Create a new C++ test target or add to existing test target
   - Link against the Grid library
   - Use a C++ testing framework (Google Test, Catch2, etc.)

3. **Alternative: Test through Swift Bridge**:
   - Create test grids using `GridBridge`
   - Verify exit directions match expected values
   - This is easier but tests through the bridge layer

## Test Coverage

Current tests cover:
- ✅ Exit direction calculations:
  - Bumpers (DownRight, UpRight)
  - Activated Bumpers (same as Bumpers)
  - Tunnels (Horizontal, Vertical)
  - Directional Bumpers (all 4 orientations)
  - Triangle Bumpers (all 4 orientations)
  - Teleporters (pass through)
  - Walls (reverse direction)
  - RotatorButtons (pass through)
- ✅ Laser animation rotation calculations:
  - InBallPath cells
  - Bumper cells
  - Activated Bumper cells
  - Triangle Bumper cells
  - Edge cells
  - Wall cells
  - RotatorButton cells
  - Splitter cells
- ✅ Video name selection logic:
  - Tunnel animations (Pass vs Bump)
  - Directional Bumper animations (Pass vs Reflect)
  - Activated Bumper animations (Active vs Pass)
  - All other cell type video names
- ⚠️ Backend C++ tests (reference only, needs implementation)

## Expected vs Actual

If tests fail, it indicates a mismatch between:
1. **Frontend implementation** (Swift) and **DirectionMaps.h** (C++)
2. **Rotation calculations** and **actual animation orientations**
3. **Video selection logic** and **expected behavior**

## Debugging Failed Tests

1. **Check DirectionMaps.h**: Verify the expected exit direction
2. **Check Frontend Implementation**: Compare with `AnimatedCellView.swift` and `AnimationManager.swift`
3. **Check Rotation Logic**: Verify rotation calculations in `getLaserAnimationRotation()`
4. **Check Video Names**: Verify video name selection in `getLaserVideoNameForCell()`

## Adding New Tests

When adding new cell types or orientations:

1. Add test cases to `OrientationTests.swift` for exit directions
2. Add test cases to `LaserAnimationRotationTests.swift` for rotations
3. Add test cases to `LaserVideoNameTests.swift` for video selection
4. Update `DirectionMaps.h` if needed
5. Update frontend implementations to match


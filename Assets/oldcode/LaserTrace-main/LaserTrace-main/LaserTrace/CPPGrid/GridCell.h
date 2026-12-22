#ifndef GRID_CELL_H
#define GRID_CELL_H

#include <string>

// Enum for Direction
enum class Direction {
    Up,
    Down,
    Left,
    Right,
    None
};

// Enum for Orientation
enum class Orientation {
    DownRight = 0,
    UpRight = 1,
    Vertical = 2,
    Horizontal = 3,
    TopRight = 4,
    TopLeft = 5,
    BottomRight = 6,
    BottomLeft = 7,
    UpLeft = 8,
    DownLeft = 9,
    SplitterUp = 10,
    SplitterRight = 11,
    SplitterDown = 12,
    SplitterLeft = 13,
    None = -1
};

// Enum for GridCellType
enum class GridCellType {
    Empty = 0,
    Entry = 1,
    Exit = 2,
    InBallPath = 3,
    Bumper = 4,
    Tunnel = 5,
    Teleporter = 6,
    ActivatedBumper = 7,
    DirectionalBumper = 8,
    RotatorButton = 9,
    Splitter = 10,
    Wall = 11,
    TriangleBumper = 12
};

// Simple struct representing a cell in the grid
class GridCell {
public:
    GridCellType type;
    Direction direction;
    Orientation orientation;
    Orientation startingOrientation;
    int teleporterIndex;
    bool hasBeenActivated;
    int rotationFactor;  // Track how many times this object has been rotated
    int placementOrder;  // Track when this object was placed relative to rotator buttons

    GridCell() : type(GridCellType::Empty), direction(Direction::None), 
                 orientation(Orientation::None), startingOrientation(Orientation::None),
                 teleporterIndex(-1), hasBeenActivated(false), rotationFactor(0),
                 placementOrder(-1) {}
};

std::string GridCellTypeToString(GridCellType type);

#endif // GRID_CELL_H

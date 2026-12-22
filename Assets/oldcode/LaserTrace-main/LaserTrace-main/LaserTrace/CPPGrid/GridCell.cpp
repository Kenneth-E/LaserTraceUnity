#include "GridCell.h"

// Converts Orientation to a string
std::string orientationToString(Orientation orientation) {
    switch (orientation) {
        case Orientation::DownRight: return "DownRight";
        case Orientation::UpRight: return "UpRight";
        case Orientation::Vertical: return "Vertical";
        case Orientation::Horizontal: return "Horizontal";
        case Orientation::TopRight: return "TopRight";
        case Orientation::TopLeft: return "TopLeft";
        case Orientation::BottomRight: return "BottomRight";
        case Orientation::BottomLeft: return "BottomLeft";
        case Orientation::SplitterUp: return "SplitterUp";
        case Orientation::SplitterRight: return "SplitterRight";
        case Orientation::SplitterDown: return "SplitterDown";
        case Orientation::SplitterLeft: return "SplitterLeft";
        case Orientation::None: return "None";
        default: throw std::invalid_argument("Unknown orientation");
    }
}

std::string GridCellTypeToString(GridCellType type) {
    switch (type) {
        case GridCellType::Entry: return "Entry";
        case GridCellType::Exit: return "Exit";
        case GridCellType::Empty: return "Empty";
        case GridCellType::InBallPath: return "InBallPath";
        case GridCellType::Teleporter: return "Teleporter";
        case GridCellType::Bumper: return "Bumper";
        case GridCellType::Tunnel: return "Tunnel";
        case GridCellType::ActivatedBumper: return "ActivatedBumper";
        case GridCellType::DirectionalBumper: return "DirectionalBumper";
        case GridCellType::RotatorButton: return "RotatorButton";
        case GridCellType::Splitter: return "Splitter";
        case GridCellType::Wall: return "Wall";
        case GridCellType::TriangleBumper: return "TriangleBumper";
        default: throw std::invalid_argument("Unknown grid cell type");
    }
}

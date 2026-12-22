#include "GridBridge.h"
#include "GridCell.h"
#include <iostream>
#include <vector>
#include <list>
#include <utility>
#include "Grid.h"

extern "C" {

    Grid_t* Grid_Create(int size, int minObjects, int maxObjects, const int* objectTypes, int objectTypesCount) {
        if (!objectTypes || objectTypesCount <= 0) {
            std::cerr << "C++: Invalid objectTypes or objectTypesCount in Grid_Create!" << std::endl;
            return nullptr;
        }

        // Create a copy of the object types array to ensure we don't modify the original
        std::vector<GridCellType> types;
        types.reserve(objectTypesCount);  // Pre-allocate space for efficiency
        
        // Safely copy the object types
        for (int i = 0; i < objectTypesCount; ++i) {
            types.push_back(static_cast<GridCellType>(objectTypes[i]));
        }

        try {
            auto grid = new Grid_t(new Grid(size, minObjects, maxObjects, types));
            return grid;
        } catch (const std::exception& e) {
            std::cerr << "C++: Exception in Grid_Create: " << e.what() << std::endl;
            return nullptr;
        }
    }

    void Grid_Destroy(Grid_t *grid) {
        if (grid) {
            delete grid->grid;
            grid->grid = nullptr;
            delete grid;
        }
    }

    void Grid_GenerateGrid(Grid_t *grid, const int* objectTypes, int objectTypesCount) {
        if (!grid || !grid->grid) {
            std::cerr << "C++: Null grid in Grid_GenerateGrid!" << std::endl;
            return;
        }

        if (!objectTypes || objectTypesCount <= 0) {
            std::cerr << "C++: Invalid objectTypes in Grid_GenerateGrid!" << std::endl;
            return;
        }

        // Create a copy of the object types array to ensure we don't modify the original
        std::vector<GridCellType> types;
        types.reserve(objectTypesCount);  // Pre-allocate space for efficiency
        for (int i = 0; i < objectTypesCount; ++i) {
            types.push_back(static_cast<GridCellType>(objectTypes[i]));
        }

        try {
            // Update the grid's stored object types
            grid->grid->objectTypes = types;
            grid->grid->generateGrid(types);
        } catch (const std::exception& e) {
            std::cerr << "C++: Exception in Grid_GenerateGrid: " << e.what() << std::endl;
        }
    }

    int Grid_GetCellType(Grid_t *grid, int row, int col) {
        if (!grid || !grid->grid) return 0;
        return static_cast<int>(grid->grid->gridCells[row][col].type);
    }

    int Grid_GetCellOrientation(Grid_t *grid, int row, int col) {
        if (!grid || !grid->grid) return 0;
        return static_cast<int>(grid->grid->gridCells[row][col].orientation);
    }

    int Grid_GetCellOriginalOrientation(Grid_t *grid, int row, int col) {
        if (!grid || !grid->grid) return 0;
        return static_cast<int>(grid->grid->gridCells[row][col].startingOrientation);
    }

    int Grid_GetTeleporterIndex(Grid_t *grid, int row, int col) {
        if (!grid || !grid->grid) {
            std::cerr << "C++: Null grid or uninitialized grid in Grid_GetTeleporterIndex" << std::endl;
            return -1; // Return a default error value
        }

        Grid* actualGrid = grid->grid;
        
        if (row < 0 || row >= actualGrid->gridSize || col < 0 || col >= actualGrid->gridSize) {
            std::cerr << "C++: Out of bounds access in Grid_GetTeleporterIndex: ("
                      << row << ", " << col << ")" << std::endl;
            return -1; // Return a default error value for out-of-bounds
        }

        return actualGrid->gridCells[row][col].teleporterIndex;
    }

    int Grid_GetOrderedPositions(Grid_t *grid, int *buffer, int bufferSize) {
        if (!grid || !grid->grid) return 0;

        const auto &orderedPositions = grid->grid->getOrderedPosList();

        int count = 0;
        for (const auto &pair : orderedPositions) {
            if (count >= bufferSize / 4) break;  // Each pair takes 4 integers
            buffer[count * 4] = pair.first.first;     // Primary row
            buffer[count * 4 + 1] = pair.first.second;  // Primary col
            buffer[count * 4 + 2] = pair.second.first;  // Secondary row
            buffer[count * 4 + 3] = pair.second.second; // Secondary col
            count++;
        }

        return count;
    }

    int Grid_GetSplitPaths(Grid_t *grid, int *buffer, int bufferSize) {
        if (!grid || !grid->grid) return 0;

        const auto &splitPaths = grid->grid->getSplitPathList();

        int count = 0;
        for (const auto &pair : splitPaths) {
            if (count >= bufferSize / 4) break;  // Each pair takes 4 integers
            buffer[count * 4] = pair.first.first;     // Primary row
            buffer[count * 4 + 1] = pair.first.second;  // Primary col
            buffer[count * 4 + 2] = pair.second.first;  // Secondary row
            buffer[count * 4 + 3] = pair.second.second; // Secondary col
            count++;
        }

        return count;
    }
}

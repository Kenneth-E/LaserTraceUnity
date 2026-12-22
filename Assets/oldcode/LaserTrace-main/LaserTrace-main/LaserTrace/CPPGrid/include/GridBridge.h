#ifndef GRID_BRIDGE_H
#define GRID_BRIDGE_H

#ifdef __cplusplus
#include "Grid.h"
extern "C" {
#endif

typedef struct Grid_t {
#ifdef __cplusplus
    Grid* grid;
    Grid_t(Grid* g) : grid(g) {}
#else
    void* grid;
#endif
} Grid_t;

Grid_t* Grid_Create(int size, int minObjects, int maxObjects, const int* objectTypes, int objectTypesCount);
void Grid_GenerateGrid(Grid_t *grid, const int* objectTypes, int objectTypesCount);
void Grid_Destroy(Grid_t *grid);
int Grid_GetCellType(Grid_t *grid, int row, int col);
int Grid_GetCellOrientation(Grid_t *grid, int row, int col);
int Grid_GetCellOriginalOrientation(Grid_t *grid, int row, int col);
int Grid_GetTeleporterIndex(Grid_t *grid, int row, int col);

// For returning ordered positions efficiently
int Grid_GetOrderedPositions(Grid_t *grid, int *buffer, int bufferSize);

#ifdef __cplusplus
}
#endif

#endif // GRID_BRIDGE_H

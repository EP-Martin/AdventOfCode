using System.Numerics;

namespace _2026.Problems;

public class Day03
{
    /*
    The local afforestation protocols call for trees in artificial forests to be somewhat evenly spaced, causing them to sometimes appear in predictable arrangements. Even if the forest has been left unattended for a while, these predictable arrangements can sometimes still be detected.

    That's where you come in. The Elves hand you a map of all of the trees in the area (your puzzle input).

    The map is a grid where each position either contains a tree (#) or just ground (.). Your job is to count the number of times that four trees occur exactly at the four corners of a grid-aligned square.

    For example, each of these small maps contains one square:

    #...#
    .....
    .....
    .....
    #...#

    .#..#
    .....
    .....
    .#..#
    .....

    .....
    .....
    .##..
    .##..
    .....

    #.###
    .##.#
    ##.##
    .#.#.
    .##.#

    These maps each contain two squares:

    #..#
    .##.
    .##.
    #..#

    #...#
    .....
    ..#.#
    .....
    #.#.#

    #...#..
    .......
    ..#...#
    .......
    #...#..
    .......
    ..#...#

    .##..
    .##.#
    .....
    #.##.
    ..##.

    This map contains 5 squares (four small and one large):

    #.#.#
    .....
    #.#.#
    .....
    #.#.#

    This map contains 30 squares:

    #####
    #####
    #####
    #####
    #####

    Analyze your map of all the trees in the area. How many squares does the map contain?
    */
    public static int CountTreeSquares(string[] file)
    {
        HashSet<(int, int)> trees = [];
        for(int i = 0; i < file.Length; i++)
        {
            for(int j = 0; j < file[i].Length; j++)
            {
                char c = file[i][j];
                if (c == '#')
                {
                    trees.Add((i, j));
                }
            }
        }

        int numSquares = 0;
        foreach(var (x, y) in trees)
        {
            int maxSquareSide = file.Length - int.Max(x, y);
            for (int k = 1; k < maxSquareSide; k++)
            {
                if (trees.Contains((x, y + k)) && trees.Contains((x + k, y)) && trees.Contains((x + k, y + k)))
                {
                    numSquares++;
                }
            }
        }

        return numSquares;
    }

    /*
    As you're finishing your analysis, one of the Elves points out that the local afforestation protocols don't actually require that the trees be planted in a grid-aligned way. The resulting squares might be rotated!

    Your job is once again to count squares, but now, you'll need to include squares at any rotation. For example, these maps each contain one square:

    #...#
    .....
    .....
    .....
    #...#

    .#...
    ....#
    .....
    #....
    ...#.

    ..#..
    .....
    #...#
    .....
    ..#..

    ....#..
    .......
    #......
    .......
    ......#
    .......
    ..#....

    These maps each contain 6 squares (four small squares, a medium square, and a large square):

    #..#..#
    .......
    .......
    #..#..#
    .......
    .......
    #..#..#

    ..#....
    ....#..
    .#....#
    ...#...
    #....#.
    ..#....
    ....#..

    This map contains 5 squares:

    #.###
    .##.#
    ##.##
    .#.#.
    .##.#

    This map contains 196 squares:

    #######
    #######
    #######
    #######
    #######
    #######
    #######

    Analyze your map again. Allowing for rotated squares, how many squares does the map contain?
    */
    public static int CountTreeSquaresWithRotation(string[] file)
    {
        HashSet<(int, int)> trees = [];
        for (int i = 0; i < file.Length; i++)
        {
            for (int j = 0; j < file[i].Length; j++)
            {
                char c = file[i][j];
                if (c == '#')
                {
                    trees.Add((i, j));
                }
            }
        }

        int numSquares = 0;
        foreach (var (x, y) in trees)
        {
            for (int i = 0; x + i < file.Length; i++)
            {
                for (int j = 1; y + j < file.Length; j++)
                {
                    // Skipping the vector transformations, the moves from node to node are essentially:
                    // -> +X, +Y
                    // -> +Y, -X
                    // -> -X, -Y
                    var (twoX, twoY) = (x + i, y + j);
                    var (threeX, threeY) = (twoX + j, twoY - i);
                    var (fourX, fourY) = (threeX - i, threeY - j);

                    if (trees.Contains((twoX, twoY)) && trees.Contains((threeX, threeY)) && trees.Contains((fourX, fourY)))
                    {
                        numSquares++;
                    }
                }
            }
        }

        return numSquares;
    }
}

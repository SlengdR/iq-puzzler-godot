using System.Collections.Generic;

public static class Pathing
{
    static readonly HashSet<(int X, int Y)> Traversed = new();
    static readonly Queue<(int X, int Y, int Step)> PathQueue = new();

    static readonly (int X, int Y)[] Offsets = [
        (1, 0),
        (0, -1),
        (-1, 0),
        (0, 1),
    ];

    static public bool HasPathToMultipleDimensions(in Board board, int x, int y, int lineLength)
    {
        bool xAxis = false,
             yAxis = false;

        Traversed.Clear();
        PathQueue.Clear();
        PathQueue.Enqueue((x, y, 0));
        while (PathQueue.TryDequeue(out var pos))
        {
            xAxis |= pos.X != x;
            yAxis |= pos.Y != y;
            if (xAxis && yAxis)
                return true;

            if (pos.Step > lineLength)
                continue;

            foreach (var offset in Offsets)
            {
                var newPos = (X: pos.X + offset.X, Y: pos.Y + offset.Y);
                if (newPos.X < 0 || newPos.X >= Board.Width ||
                    newPos.Y < 0 || newPos.Y >= Board.Height)
                    continue;

                // Occupied slot.
                if (board[newPos.X, newPos.Y])
                    continue;

                if (Traversed.Add(newPos) == false)
                    continue;

                PathQueue.Enqueue((newPos.X, newPos.Y, Step: pos.Step + 1));
            }
        }

        return false;
    }
}
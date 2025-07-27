using Godot;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

public partial class IqPuzzlerEngine : Node
{
	public static IqPuzzlerEngine Instance { get; private set; }
	public bool IsStopping { get; set; }
	public Piece[] Pieces { get; set; }
	public Stopwatch Stopwatch { get; set; }
	public int FinishedBoards { get; set; }
	public List<Board> SolvedBoards { get; set; }
	public int SolvedBoardsCount => SolvedBoards?.Count ?? 0;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Pieces = [
			new Piece(4, 2, 2, '#', Symmetry.None, [
				true, true, false, false,
				false, true, true, true,
			]),
			new Piece(3, 3, 2, '#', Symmetry.Mirror, [
				true, false, false,
				true, false, false,
				true, true, true,
			]),
			new Piece(2, 2, 1, '#', Symmetry.Mirror, [
				true, false,
				true, true,
			]),
			new Piece(4, 2, 2, '#', Symmetry.None, [
				false, true, false, false,
				true, true, true, true,
			]),
			new Piece(4, 2, 3, '#', Symmetry.Mirror, [
				true, false, false, false,
				true, true, true, true,
			]),
			new Piece(3, 2, 1, '#', Symmetry.None, [
				true, true, false,
				true, true, true,
			]),
			new Piece(3, 3, 1, '#', Symmetry.None, [
				true, false, false,
				true, true, true,
				false, true, false,
			]),
			new Piece(3, 2, 1, '#', Symmetry.Mirror, [
				true, false, true,
				true, true, true,
			]),
			new Piece(3, 2, 1, '#', Symmetry.Rotational, [
				true, true, false,
				false, true, true,
			]),
			new Piece(3, 2, 1, '#', Symmetry.Mirror, [
				false, true, false,
				true, true, true,
			]),
			new Piece(3, 3, 1, '#', Symmetry.Mirror, [
				true, false, false,
				true, true, false,
				false, true, true,
			]),
			new Piece(3, 2, 2, '#', Symmetry.Mirror, [
				true, false, false,
				true, true, true,
			]),
		];
		Pieces = [.. Pieces.OrderByDescending(p => p.LineLength)];
		IsStopping = true;

	}

	public override void _EnterTree()
	{
		if (Instance != null)
		{
			this.QueueFree(); // The Singletone is already loaded, kill this instance
		}
		Instance = this;
	}

	public void StopSolving()
	{
		IsStopping = true;
	}

	public bool Solve()
	{
		try
		{
			var board = new Board();
			Stopwatch = Stopwatch.StartNew();
			SolvedBoards = new List<Board>();
			FinishedBoards = 0;
			IsStopping = false;
			Task.Run(() => DoSolve(board, 0));
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
	
	private bool DoSolve(Board board, int index)
	{
		if (Pieces.Length == index)
		{
			FinishedBoards++;
			SolvedBoards.Add(board);

			return IsStopping || SolvedBoards.Count >= 10_000;
		}
		var piece = Pieces[index];
		var positions = GetValidPositions(board, piece, Pieces.AsSpan(index + 1));
		if (positions.Count == 0)
		{
			FinishedBoards++;
			return IsStopping;
		}
		foreach (var position in positions)
		{
			var newBoard = board;
			newBoard.AddPiece(
				position.Piece,
				position.X,
				position.Y,
				position.Transform);
			if (DoSolve(newBoard, index + 1))
			{
				return true;
			}
		}
		return IsStopping;
	}

	private List<PiecePosition> GetValidPositions(in Board board, Piece piece, Span<Piece> remainingPieces)
	{
		var list = new List<PiecePosition>(320);

		var transforms = piece.Symmetry switch
		{
			Symmetry.None => PieceTransformExtensions.AllValues,
			Symmetry.Mirror => PieceTransformExtensions.NativeValues,
			Symmetry.Rotational => PieceTransformExtensions.RotationalSymmetryValues,
			_ => throw new IndexOutOfRangeException(),
		};

		foreach (var transform in transforms)
		{
			var extents = transform.GetExtents(piece);
			var maxX = Board.Width - extents.Width;
			var maxY = Board.Height - extents.Height;

			for (var y = 0; y <= maxY; y++)
			{
				for (var x = 0; x <= maxX; x++)
				{
					if (IsValidPlacement(board, piece, x, y, transform, extents, remainingPieces) == false)
						continue;

					list.Add(new PiecePosition
					{
						Piece = piece,
						X = x,
						Y = y,
						Transform = transform,
					});
				}
			}
		}

		return list;
	}

	private bool IsValidPlacement(Board board, Piece piece, int posX, int posY, PieceTransform transform, (int Width, int Height) extents, Span<Piece> remainingPieces)
	{
		if (board.CanPlace(piece, posX, posY, transform) == false)
			return false;

		var lineLength = 0;
		foreach (var remainingPiece in remainingPieces)
			lineLength = Math.Max(lineLength, remainingPiece.LineLength);

		board.AddPiece(piece, posX, posY, transform);
		for (var y = 0; y < Board.Height; y++)
		{
			for (var x = 0; x < Board.Width; x++)
			{
				// Skip occupied slots; We only need to check if any of the empty slots left makes this placement invalid.
				if (board[x, y])
					continue;

				if (Pathing.HasPathToMultipleDimensions(board, x, y, lineLength))
					continue;

				return false;
			}
		}
		return true;
	}

}

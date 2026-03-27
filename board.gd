extends Node2D

var solve_label_text: String :
	get:
		return str("Finished: ", IqPuzzlerEngine.FinishedBoards, "\nSolved: ", IqPuzzlerEngine.SolvedBoardsCount) 
# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	%SolveLabel.text = solve_label_text
	for board_element: BoardElement in %BoardElements.get_children():
		pass

func _process(delta: float) -> void:
	%SolveLabel.text = solve_label_text
	%SolveButton.text = "Solve" if IqPuzzlerEngine.IsStopping else "Stop"


func _on_solve_button_pressed() -> void:
	if %SolveButton.text == "Solve":
		IqPuzzlerEngine.Solve()
	else:
		IqPuzzlerEngine.StopSolving()

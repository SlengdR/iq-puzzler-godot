extends Node2D

@onready var _temporary: bool = false
@onready var _invalid: bool = false
@onready var _invalid_color: Color = Color.CRIMSON
@export var _color: Color

func _ready() -> void:
	for color_rect: ColorRect in %PieceElements.get_children():
		color_rect.color = _color
		
func get_temporary() -> bool:
	return _temporary

func set_temporary(temporary: bool):
	print("Setting temporary")
	_temporary = temporary
	for color_rect: ColorRect in %PieceElements.get_children():
		color_rect.color.a = 0.2 if _temporary else 1

func set_invalid(invalid: bool):
	_invalid = invalid
	for color_rect: ColorRect in %PieceElements.get_children():
		color_rect.color = _invalid_color if _invalid else _color


func _on_area_2d_area_entered(area: Area2D) -> void:
	set_invalid(true)


func _on_area_2d_area_exited(area: Area2D) -> void:
	set_invalid(false)

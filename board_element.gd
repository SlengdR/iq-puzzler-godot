extends Node2D
class_name BoardElement

@onready var piece = preload("res://pink_piece.tscn")
signal hovering(position: Vector2)
signal stop_hovering()

func _on_area_2d_mouse_entered() -> void:
	hovering.emit(%Panel.position)


func _on_area_2d_mouse_exited() -> void:
	stop_hovering.emit()

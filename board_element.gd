extends Node2D

@onready var piece = preload("res://pink_piece.tscn")
var instance


func _on_area_2d_mouse_entered() -> void:
	#if instance != null:
		#return
	instance = piece.instantiate()
	instance.set_temporary(true)
	instance.position = %Panel.position + Vector2(5, 5)
	%Pieces.add_child(instance)


func _on_area_2d_mouse_exited() -> void:
	print("Invalid: " + ("true" if instance._invalid else "false")  + ", temp: " + ("true" if instance.get_temporary() else "false"))
	#if instance._temporary == true:
		#return
	%Pieces.remove_child(instance)
	instance = null


func _on_panel_gui_input(event: InputEvent) -> void:
	if event.is_action_released("add_piece") and instance._invald != true:
		print("Invalid: " + instance._invalid + ", temp: " + instance._temporary)
		#instance.set_temporary(false)

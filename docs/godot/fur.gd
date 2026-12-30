# Lets the fur of a BadMonsters monster sway in the wind and trail behind it. Put it on the root of the imported scene,
# with fur.gdshader beside it. Monsters without fur are left alone.
extends Node3D

@export var wind := 0.25

var _fur: ShaderMaterial
var _late: Vector3
var _speed: Vector3

func _ready() -> void:
	for mesh in find_children("*", "MeshInstance3D", true, false):
		for i in mesh.mesh.get_surface_count():
			var own: Material = mesh.mesh.surface_get_material(i)
			if own == null or own.resource_name != "Fur":
				continue
			if _fur == null:
				_fur = ShaderMaterial.new()
				_fur.shader = load((get_script() as Script).resource_path.get_base_dir() + "/fur.gdshader")
				_fur.set_shader_parameter("hair", own.albedo_texture)
			mesh.set_surface_override_material(i, _fur)
	_late = global_position
	set_process(_fur != null)

func _process(delta: float) -> void:
	var step := minf(delta, 0.03)
	_speed += ((global_position - _late) * 225.0 - _speed * 10.8) * step
	_late += _speed * step
	if _late.distance_to(global_position) > 3.0: # it was put somewhere else
		_late = global_position
		_speed = Vector3.ZERO
	_fur.set_shader_parameter("pull", _late - global_position)
	_fur.set_shader_parameter("wind", wind)

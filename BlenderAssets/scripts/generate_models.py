import bpy, os
export_dir = os.path.abspath("../../UnityClient/Assets/Models/Vehicles")
os.makedirs(export_dir, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 0.6, 0))
bpy.context.active_object.scale = (2.1, 0.55, 4.4)
bpy.ops.export_scene.obj(filepath=os.path.join(export_dir, "CyberCar_V8.obj"))

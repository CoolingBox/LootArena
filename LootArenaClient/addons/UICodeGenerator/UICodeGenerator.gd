@tool
extends EditorPlugin

var _generate_button:Button

func _enable_plugin() -> void:
	# Add autoloads here.
	_generate_button=Button.new()
	_generate_button.text="UI代码生成"
	_generate_button.name="UI代码生成"
	add_control_to_dock(EditorPlugin.DOCK_SLOT_RIGHT_BL,_generate_button)
	_generate_button.pressed.connect(generate)
	pass


func _disable_plugin() -> void:
	# Remove autoloads here.
	_generate_button.pressed.disconnect(generate)
	remove_control_from_docks(_generate_button)
	_generate_button.queue_free()
	pass
	
# UI资源绝对路径
static var _ui_res_path: String = ProjectSettings.globalize_path("res://Resources/UI/")

# UI Item资源绝对路径
static var _ui_item_res_path: String = ProjectSettings.globalize_path("res://Resources/UI/Item/")

# UI代码生成路径
static var _ui_code_path: String = ProjectSettings.globalize_path("res://Scripts/Game/UI/")

# UI代码绑定路径
static var _ui_code_bind_path: String = ProjectSettings.globalize_path("res://Scripts/Game/UI/Generate")

#UI Item 代码绑定路径
static var _ui_item_code_bind_path: String = ProjectSettings.globalize_path("res://Scripts/Game/UI/Generate/Item")

static func generate():
	_start()
	
	# 1. 获取所有UI资源
	var ui_res_files: Array[String] = []
	var dir: DirAccess = DirAccess.open(_ui_res_path)
	if dir:
		dir.list_dir_begin()
		var file_name: String = dir.get_next()
		while file_name != "":
			if file_name.ends_with(".tscn"):
				ui_res_files.append(_ui_res_path + "/" + file_name)
			file_name = dir.get_next()
		dir.list_dir_end()
	
	# 2. 生成UI代码
	_generate_ui_code(ui_res_files)
	
	# 3. 生成UI绑定代码
	_generate_ui_code_bind(ui_res_files)
	
	# 4. 生成UI Item 绑定代码
	_generate_ui_item_code_bind()

	_end()

static func _generate_ui_code_bind(ui_res_files: Array[String]):
	for full_name in ui_res_files:
		var name: String = full_name.get_file().get_basename()
		print_rich("[color=Cyan]正在生成UI绑定代码:[/color]" + name)
		var path: String = _ui_code_bind_path + "/" + name + "Bind.cs"
		
		var packed_scene: PackedScene = ResourceLoader.load(full_name) as PackedScene
		var panel: Node = packed_scene.instantiate()
		var all_children: Array[Node] = _get_all_children(panel)

		
		# 过滤出以T开头的节点
		var filtered_children: Array[Node] = []
		for child in all_children:
			var child_name: StringName = child.name
			if child_name.length() > 0 and child_name.begins_with("T"):
				filtered_children.append(child)
		
		var sb: Array[Variant] = []
		sb.append("using Godot;")
		sb.append("using TinyFramework;")
		sb.append("")
		sb.append("public partial class " + name + ":BasePanel")
		sb.append("{")
		for child in filtered_children:
			sb.append("\tprivate " + child.get_class() + " _" + child.name + ";")
		
		sb.append("\tpublic override void OnBind(Control control)")
		sb.append("\t{")
		sb.append("\t\tbase.OnBind(control);")
		for child in filtered_children:
			sb.append("\t\t_" + child.name + " = GameObject.FindChild(\"" + child.name + "\") as " + child.get_class() + ";")
		sb.append("\t}")
		sb.append("")
		
		sb.append("}")
		
		var file: FileAccess = FileAccess.open(path, FileAccess.WRITE)
		if file:
			file.store_string("\n".join(sb))
			file.close()
		
		panel.queue_free()
		
static func _generate_ui_item_code_bind():
	var ui_res_files: Array[String] = []
	var dir: DirAccess = DirAccess.open(_ui_item_res_path)
	if dir:
		dir.list_dir_begin()
		var file_name: String = dir.get_next()
		while file_name != "":
			if file_name.ends_with(".tscn"):
				ui_res_files.append(_ui_item_res_path + "/" + file_name)
			file_name = dir.get_next()
		dir.list_dir_end()
		
	for full_name in ui_res_files:
		var name: String = full_name.get_file().get_basename()
		print_rich("[color=Cyan]正在生成UIItem绑定代码:[/color]" + name)
		var path: String = _ui_item_code_bind_path + "/" + name + "Bind.cs"
		
		var packed_scene: PackedScene = ResourceLoader.load(full_name) as PackedScene
		var panel: Node = packed_scene.instantiate()
		var all_children: Array[Node] = _get_all_children(panel)

		
		# 过滤出以T开头的节点
		var filtered_children: Array[Node] = []
		for child in all_children:
			var child_name: StringName = child.name
			if child_name.length() > 0 and child_name.begins_with("T"):
				filtered_children.append(child)
		
		var sb: Array[Variant] = []
		sb.append("using Godot;")
		sb.append("using TinyFramework;")
		sb.append("")
		sb.append("public partial class " + name + ":BaseItem")
		sb.append("{")
		for child in filtered_children:
			sb.append("\tpublic " + child.get_class() + " _" + child.name + ";")
		
		sb.append("\tpublic override void OnBind(Control control)")
		sb.append("\t{")
		sb.append("\t\tbase.OnBind(control);")
		for child in filtered_children:
			sb.append("\t\t_" + child.name + " = GameObject.FindChild(\"" + child.name + "\") as " + child.get_class() + ";")
		sb.append("\t}")
		sb.append("")
		
		sb.append("}")
		
		var file: FileAccess = FileAccess.open(path, FileAccess.WRITE)
		if file:
			file.store_string("\n".join(sb))
			file.close()
		
		panel.queue_free()

static func _get_all_children(node: Node) -> Array[Node]:
	var list: Array[Node] = []
	# 调用递归方法
	_get_all_children_recursive(node, list)
	return list

static func _get_all_children_recursive(node: Node, list: Array[Node]):
	for child in node.get_children():
		list.append(child)
		_get_all_children_recursive(child, list)

static func _generate_ui_code(ui_res_files: Array[String]):
	for full_name in ui_res_files:
		var name: String = full_name.get_file().get_basename()
		print_rich("[color=Cyan]正在生成UI代码:[/color]" + name)
		var path: String = _ui_code_path + "/" + name + ".cs"
		if FileAccess.file_exists(path):
			# 如果文件已经存在，则跳过
			print_rich("[color=Cyan]" + name + ".cs 文件已存在,跳过[/color]")
			continue
		
		var sb: Array[Variant] = []
		sb.append("using Godot;")
		sb.append("using TinyFramework;")
		sb.append("")
		sb.append("public partial class " + name + ":BasePanel")
		sb.append("{")
		
		sb.append("\tpublic override void OnShow()")
		sb.append("\t{")
		sb.append("\t\tbase.OnShow();")
		sb.append("\t}")
		sb.append("")
		
		sb.append("\tpublic override void OnHide()")
		sb.append("\t{")
		sb.append("\t\tbase.OnHide();")
		sb.append("\t}")
		sb.append("")
		
		sb.append("}")
		
		var file: FileAccess = FileAccess.open(path, FileAccess.WRITE)
		if file:
			file.store_string("\n".join(sb))
			file.close()

static func _start():
	print_rich("[color=Green]UI代码生成启动[/color]")
	
	# 判定是否存在生成代码的文件夹
	if not DirAccess.dir_exists_absolute(_ui_code_path):
		DirAccess.open("res://").make_dir_recursive(_ui_code_path)
	
	# 判定是否存在绑定代码的文件夹
	if not DirAccess.dir_exists_absolute(_ui_code_bind_path):
		DirAccess.open("res://").make_dir_recursive(_ui_code_bind_path)
		
	# 判定是否存在Item绑定代码的文件夹
	if not DirAccess.dir_exists_absolute(_ui_item_code_bind_path):
		DirAccess.open("res://").make_dir_recursive(_ui_item_code_bind_path)

static func _end():


	print_rich("[color=Green]UI代码生成完毕[/color]")
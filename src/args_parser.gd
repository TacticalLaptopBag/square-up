class_name ArgsParser
extends Object


static var _parsed_args: Dictionary[String, String] = {}
static var _have_args_been_parsed := false

static func get_args() -> Dictionary[String, String]:
	if _have_args_been_parsed:
		return _parsed_args

	var args := OS.get_cmdline_user_args()
	var key := ""
	for arg in args:
		if key.is_empty() and arg.begins_with("--") or arg.begins_with("++"):
			# Don't store the -- or ++
			key = arg.substr(2)
		elif not key.is_empty():
			_parsed_args[key] = arg
			key = ""
	_have_args_been_parsed = true
	return _parsed_args

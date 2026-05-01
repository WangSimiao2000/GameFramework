class_name TextUtil
extends RefCounted

## 文本工具类 - 字符串分割、数字格式化、时间格式化


static func split_str(s: String, separator: String = ";") -> PackedStringArray:
	if s.is_empty():
		return PackedStringArray()
	return s.split(separator)


static func split_str_to_int(s: String, separator: String = ";") -> PackedInt32Array:
	var parts := split_str(s, separator)
	var result := PackedInt32Array()
	for p in parts:
		result.append(int(p))
	return result


static func get_num_str(value: int, length: int) -> String:
	var s := str(value)
	while s.length() < length:
		s = "0" + s
	return s


static func second_to_hms(total_seconds: int, trim_zero: bool = false,
                           pad_two: bool = false, h_suffix: String = "h",
                           m_suffix: String = "m", s_suffix: String = "s") -> String:
	if total_seconds < 0:
		total_seconds = 0
	var h := total_seconds / 3600
	var m := (total_seconds % 3600) / 60
	var s := total_seconds % 60

	var result := ""
	if h != 0 or not trim_zero:
		result += (get_num_str(h, 2) if pad_two else str(h)) + h_suffix
	if m != 0 or not trim_zero or h != 0:
		result += (get_num_str(m, 2) if pad_two else str(m)) + m_suffix
	if s != 0 or not trim_zero or h != 0 or m != 0:
		result += (get_num_str(s, 2) if pad_two else str(s)) + s_suffix
	if result.is_empty():
		result = "0" + s_suffix
	return result


static func second_to_colon_format(total_seconds: int) -> String:
	return second_to_hms(total_seconds, true, true, ":", ":", "")


static func big_number_to_string(num: int) -> String:
	if num >= 100000000:
		return "%d亿%d千万" % [num / 100000000, (num % 100000000) / 10000000]
	elif num >= 10000:
		return "%d万%d千" % [num / 10000, (num % 10000) / 1000]
	return str(num)

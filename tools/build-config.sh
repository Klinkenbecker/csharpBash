# The one reader of tools/build.config, the details of this machine that the project's scripts need (the architect's
# design, 2026-11-29; go 2026-12-01). The file is `key = value` lines and `#` comments, as ~/.bash/etc/csharpBash.config;
# it is read here, never sourced. It is not tracked: tools/build.config.example lists every key, not set.
#
# A script sources this file, then names every key it reads, before it does anything else:
#   . "$root/tools/build-config.sh"; build_config git installgen
# Each key's value is then in bc_<key> (`-` as `_`): bc_git, bc_benchmark_git_bash, ...
# Three states per key: a value; not set (empty or absent): the script stops, naming the file and every unset key it
# reads; `none`: deliberately absent, allowed only for the optional keys msys and benchmark-git-bash (bc_ is then
# empty), refused for the others. Only the keys the running script reads count.
# No tools/build.config: the example is copied into place (`cp -n`, never over a file), then the script stops, naming
# the keys to set.
build_config() {
	local root file example line k v key
	root=$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)
	file=$root/tools/build.config
	example=$root/tools/build.config.example
	if [ ! -f "$file" ]; then
		cp -n "$example" "$file" || { echo "build config: cannot copy $example to $file" >&2; exit 2; }
		echo "build config: $file was missing: copied from tools/build.config.example. Set in it: $*" >&2
		exit 2
	fi
	local -A val=()
	while IFS= read -r line || [ -n "$line" ]; do
		line=${line%$'\r'}
		line=${line#"${line%%[![:space:]]*}"}
		[ -z "$line" ] && continue
		[ "${line:0:1}" = "#" ] && continue
		case $line in
			*=*) ;;
			*) echo "build config: $file: not 'key = value': $line" >&2; exit 2 ;;
		esac
		k=${line%%=*}; v=${line#*=}
		k=${k%"${k##*[![:space:]]}"}
		v=${v#"${v%%[![:space:]]*}"}; v=${v%"${v##*[![:space:]]}"}
		val[$k]=$v
	done < "$file"
	local unset_keys=() refused=()
	for key in "$@"; do
		v=${val[$key]-}
		if [ -z "$v" ]; then
			unset_keys+=("$key")
		elif [ "$v" = none ]; then
			case $key in
				msys|benchmark-git-bash) v= ;;
				*) refused+=("$key") ;;
			esac
		fi
		printf -v "bc_${key//-/_}" '%s' "$v"
	done
	[ ${#unset_keys[@]} -eq 0 ] || echo "build config: not set in $file: ${unset_keys[*]}" >&2
	[ ${#refused[@]} -eq 0 ] || echo "build config: 'none' is allowed only for msys and benchmark-git-bash; set a value in $file for: ${refused[*]}" >&2
	[ ${#unset_keys[@]} -eq 0 ] && [ ${#refused[@]} -eq 0 ] || exit 2
}

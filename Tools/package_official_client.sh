set -euo pipefail

engine_props=RobustToolbox/MSBuild/Robust.Engine.Version.props
read_engine_version() {
    sed -n 's:.*<Version>\(.*\)</Version>.*:\1:p' "$engine_props"
}

engine_version=$(read_engine_version)
if [[ ! $engine_version =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]]; then
    echo "Versão inválida em $engine_props."
    exit 1
fi

official_remote=https://github.com/space-wizards/RobustToolbox.git
official_tag="v$engine_version"
git ls-remote --exit-code --refs "$official_remote" "refs/tags/$official_tag"

server_engine=$(git -C RobustToolbox rev-parse HEAD)
engine_backup=$(mktemp -d)
mv RobustToolbox "$engine_backup/QuietToolbox"
git clone --branch "$official_tag" --depth 1 --recurse-submodules "$official_remote" RobustToolbox

if [[ $(read_engine_version) != "$engine_version" ]]; then
    echo "A tag $official_tag não declara a versão esperada."
    exit 1
fi

mapfile -d '' -t image_projects < <(git grep -lzF 'TraumaStation.ImageSharp' -- '*.csproj' || test "$?" -eq 1)
if (( ${#image_projects[@]} > 0 )); then
    sed -i 's/"TraumaStation\.ImageSharp"/"SixLabors.ImageSharp"/g' "${image_projects[@]}"
fi

dotnet run --project Content.Packaging --configuration Release -- client --no-wipe-release "$@"

client_engine=$(git -C RobustToolbox rev-parse HEAD)
printf 'engine_version=%s\nserver_engine=%s\nclient_engine=%s\n' \
    "$engine_version" "$server_engine" "$client_engine" >> "$GITHUB_OUTPUT"

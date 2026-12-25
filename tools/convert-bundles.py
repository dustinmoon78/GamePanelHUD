"""Make the GamePanelHUD asset bundles built for SPT 4.1 (Mono) loadable in SPT 5.0 (IL2CPP).

Unity looks up the class of a component by assembly, namespace and name. In an IL2CPP game there is no
GamePanelHUDCompass.dll to look into: the plugin injects its classes at runtime, and they are only found through an
assembly the game has. So this script changes the assembly name of the plugins' MonoScripts to Assembly-CSharp.
Everything else in the bundles stays as it is.

Needs:  pip install UnityPy
Usage:  python tools/convert-bundles.py <folder with the 4.1 bundles> <output folder>
"""
import re
import sys
from pathlib import Path

import UnityPy

OLD_ASSEMBLY = re.compile(r"GamePanelHUD\w+(\.dll)?")
NEW_ASSEMBLY = "Assembly-CSharp"


def scripts(env):
    return [obj for obj in env.objects if obj.type.name == "MonoScript"]


def convert(source):
    env = UnityPy.load(str(source))
    changed = []

    for obj in scripts(env):
        tree = obj.read_typetree()

        if not OLD_ASSEMBLY.fullmatch(tree["m_AssemblyName"]):
            continue

        tree["m_AssemblyName"] = NEW_ASSEMBLY
        obj.save_typetree(tree)
        changed.append(f"{tree['m_Namespace']}.{tree['m_ClassName']}")

    if not changed:
        sys.exit(f"{source} has no scripts of GamePanelHUD, is it converted already?")

    before = {obj.path_id: obj.type.name for obj in env.objects}
    data = env.file.save(packer="lz4")

    # read the result back before it replaces anything
    result = UnityPy.load(data)
    assert {obj.path_id: obj.type.name for obj in result.objects} == before, "objects got lost"
    assert not any(OLD_ASSEMBLY.fullmatch(obj.read_typetree()["m_AssemblyName"]) for obj in scripts(result))

    return data, sorted(changed)


def main(source, target):
    bundles = sorted(Path(source).glob("*.bundle"))

    if not bundles:
        sys.exit(f"No bundles in {source}")

    # convert all of them first, so that a failure doesn't leave a mix of old and new bundles behind
    results = [(bundle.name, *convert(bundle)) for bundle in bundles]

    Path(target).mkdir(parents=True, exist_ok=True)

    for name, data, changed in results:
        (Path(target) / name).write_bytes(data)

        print(f"{name}: {len(changed)} scripts now belong to {NEW_ASSEMBLY}")
        print("\n".join(f"  {script}" for script in changed))


if __name__ == "__main__":
    if len(sys.argv) != 3:
        sys.exit(__doc__)

    main(sys.argv[1], sys.argv[2])

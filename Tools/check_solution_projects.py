import sys
import xml.etree.ElementTree as ET
from pathlib import Path


def missing_projects(solution: Path) -> list[str]:
    projects = ET.parse(solution).getroot().iter("Project")
    return [project.attrib["Path"] for project in projects
            if not (solution.parent / project.attrib["Path"].replace("\\", "/")).is_file()]


if __name__ == "__main__":
    solution = Path(sys.argv[1] if len(sys.argv) > 1 else "SpaceStation14.slnx")
    missing = missing_projects(solution)
    for project in missing:
        print(f"::error file={solution}::Projeto ausente na solução: {project}")
    sys.exit(bool(missing))

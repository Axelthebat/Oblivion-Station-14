from datetime import datetime
from pathlib import Path

import yaml

CHANGELOG_DIR = Path("Resources/Changelog")
ENTRY_TYPES = {"Add", "Remove", "Fix", "Tweak"}


def validate_changelog() -> None:
    oblivion = yaml.safe_load((CHANGELOG_DIR / "OblivionChangelog.yml").read_text(encoding="utf-8"))
    whiskey = yaml.safe_load((CHANGELOG_DIR / "WhiskeyChangelog.yml").read_text(encoding="utf-8"))

    if oblivion["Name"] != "Oblivionlog" or oblivion["Order"] >= whiskey["Order"]:
        raise ValueError("A aba do Oblivion deve aparecer antes da aba da Whiskey.")

    previous_id = max(entry["id"] for entry in whiskey["Entries"])
    entries = oblivion["Entries"]
    if not entries:
        raise ValueError("O changelog do Oblivion precisa de pelo menos uma entrada.")

    for entry in entries:
        entry_id = entry["id"]
        if type(entry_id) is not int or not previous_id < entry_id <= 2_147_483_647:
            raise ValueError(f"ID inválido ou fora da sequência: {entry_id}.")
        if not entry["author"].strip() or not entry["time"]:
            raise ValueError(f"A entrada {entry_id} precisa de autor e data.")
        try:
            # o cliente faz DateTime.Parse sem tratamento: uma data invalida
            # derruba o carregamento de todos os changelogs
            datetime.fromisoformat(str(entry["time"]))
        except ValueError:
            raise ValueError(f"Data inválida na entrada {entry_id}: {entry['time']!r}.") from None
        if not entry["changes"] or any(change["type"] not in ENTRY_TYPES or not change["message"].strip()
                                       for change in entry["changes"]):
            raise ValueError(f"Alterações inválidas na entrada {entry_id}.")
        previous_id = entry_id

    print(f"Changelog do Oblivion validado: {len(entries)} entradas.")


if __name__ == "__main__":
    validate_changelog()

from datetime import date, datetime
from pathlib import Path

import yaml

CHANGELOG_DIR = Path("Resources/Changelog")
ENTRY_TYPES = {"Add", "Remove", "Fix", "Tweak"}


def validate_changelog() -> None:
    oblivion = yaml.safe_load((CHANGELOG_DIR / "OblivionChangelog.yml").read_text(encoding="utf-8"))
    whiskey = yaml.safe_load((CHANGELOG_DIR / "WhiskeyChangelog.yml").read_text(encoding="utf-8"))

    # o cliente le Order como int (ChangelogManager): -3.5 ou true quebram o carregamento
    for name, changelog in (("Oblivion", oblivion), ("Whiskey", whiskey)):
        order = changelog.get("Order")
        if type(order) is not int or not -2_147_483_648 <= order <= 2_147_483_647:
            raise ValueError(f"Order do changelog {name} precisa ser inteiro de 32 bits: {order!r}.")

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
        raw_time = entry["time"]
        if isinstance(raw_time, (datetime, date)):
            time_valid = True
        elif isinstance(raw_time, str) and raw_time.strip():
            texto = raw_time.strip()
            if texto.endswith("Z"):
                texto = texto[:-1] + "+00:00"
            try:
                datetime.fromisoformat(texto)
                time_valid = True
            except ValueError:
                time_valid = False
        else:
            time_valid = False
        if not entry["author"].strip() or not time_valid:
            raise ValueError(f"A entrada {entry_id} precisa de autor e data.")
        if not entry["changes"] or any(change["type"] not in ENTRY_TYPES or not change["message"].strip()
                                       for change in entry["changes"]):
            raise ValueError(f"Alterações inválidas na entrada {entry_id}.")
        previous_id = entry_id

    print(f"Changelog do Oblivion validado: {len(entries)} entradas.")


if __name__ == "__main__":
    validate_changelog()

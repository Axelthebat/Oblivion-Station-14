#!/usr/bin/env python3
# SPDX-FileCopyrightText: 2024 Pieter-Jan Briers <pieterjan.briers+git@gmail.com>
# SPDX-FileCopyrightText: 2024 Piras314 <p1r4s@proton.me>
# SPDX-FileCopyrightText: 2025 Aiden <28298836+Aidenkrz@users.noreply.github.com>
# SPDX-FileCopyrightText: 2025 Aiden <aiden@djkraz.com>
#
# SPDX-License-Identifier: AGPL-3.0-or-later

import os
import re
from pathlib import Path
from urllib.parse import urlsplit

import requests

RELEASE_DIR = Path("release")
LEGACY_CDN_HOST = "cdn.goobstation.com"


def canonical_host(url: str) -> str:
    # Compara o host que o requests vai usar de fato: ele decodifica
    # percent-escapes (https://%63dn.goobstation.com vira cdn.goobstation.com).
    try:
        prepared = requests.Request("POST", url).prepare().url
    except requests.exceptions.RequestException as error:
        raise ValueError("Configure PUBLISH_CDN_URL with the Oblivion HTTPS CDN address.") from error
    return (urlsplit(prepared).hostname or "").rstrip(".")


def get_publish_endpoint() -> str:
    cdn_url = os.environ.get("PUBLISH_CDN_URL", "").strip().rstrip("/")
    cdn = urlsplit(cdn_url)
    if (cdn.scheme != "https" or not cdn.hostname
            or canonical_host(cdn_url) in ("", LEGACY_CDN_HOST)
            or cdn.username is not None or cdn.query or cdn.fragment):
        raise ValueError("Configure PUBLISH_CDN_URL with the Oblivion HTTPS CDN address.")

    fork_id = os.environ.get("PUBLISH_FORK_ID", "").strip()
    if not re.fullmatch(r"[A-Za-z0-9_-]+", fork_id) or fork_id.lower() == "trauma":
        raise ValueError("Configure PUBLISH_FORK_ID with the Oblivion fork identifier.")

    return f"{cdn_url}/fork/{fork_id}/publish"


def get_files_to_publish() -> list[Path]:
    client = RELEASE_DIR / "SS14.Client.zip"
    servers = sorted(path for path in RELEASE_DIR.glob("SS14.Server_*.zip") if path.is_file())
    if not client.is_file() or not servers:
        raise ValueError("The release must include the client and at least one server package.")
    return [client, *servers]


def publish_request(session: requests.Session, url: str, **kwargs) -> None:
    response = session.post(url, timeout=(10, 300), allow_redirects=False, **kwargs)
    response.raise_for_status()
    if not 200 <= response.status_code < 300:
        raise RuntimeError(f"Unexpected CDN status: {response.status_code}")


def main() -> None:
    endpoint = get_publish_endpoint()
    engine_version = os.environ.get("ENGINE_VERSION", "")
    if not re.fullmatch(r"[0-9]+\.[0-9]+\.[0-9]+", engine_version):
        raise ValueError("ENGINE_VERSION must match the version validated during packaging.")

    version = os.environ["GITHUB_SHA"]
    token = os.environ.get("PUBLISH_TOKEN", "").strip()
    if not token:
        raise ValueError("Configure PUBLISH_TOKEN in the release environment.")

    packages = get_files_to_publish()
    with requests.Session() as session:
        session.headers["Authorization"] = f"Bearer {token}"

        print(f"Starting publish on Robust.Cdn for version {version}")
        publish_request(session, f"{endpoint}/start", json={
            "version": version,
            "engineVersion": engine_version,
        })

        for package in packages:
            print(f"Publishing {package.name}")
            with package.open("rb") as stream:
                publish_request(session, f"{endpoint}/file", data=stream, headers={
                    "Content-Type": "application/octet-stream",
                    "Robust-Cdn-Publish-File": package.name,
                    "Robust-Cdn-Publish-Version": version,
                })

        publish_request(session, f"{endpoint}/finish", json={"version": version})
        print("Publish completed.")


if __name__ == "__main__":
    main()

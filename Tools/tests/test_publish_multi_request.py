import os
from pathlib import Path
import tempfile
import unittest
from unittest.mock import patch

from Tools import publish_multi_request as publisher


class PublishTests(unittest.TestCase):
    def setUp(self):
        self.configuration = {
            "PUBLISH_TOKEN": "token-de-teste",
            "GITHUB_SHA": "a" * 40,
            "PUBLISH_CDN_URL": "https://cdn.example.invalid/",
            "PUBLISH_FORK_ID": "Oblivion",
            "ENGINE_VERSION": "297.0.0",
        }

    def test_usa_destino_configurado_e_envia_apenas_pacotes(self):
        with tempfile.TemporaryDirectory() as directory:
            release = Path(directory)
            (release / "SS14.Client.zip").write_bytes(b"client")
            (release / "SS14.Server_linux-x64.zip").write_bytes(b"server")
            (release / "build.binlog").write_bytes(b"log")
            with patch.dict(os.environ, self.configuration, clear=True), \
                    patch.object(publisher, "RELEASE_DIR", release), \
                    patch.object(publisher.requests.Session, "post") as post:
                post.return_value.status_code = 200
                publisher.main()
                requests = post.call_args_list
                base = "https://cdn.example.invalid/fork/Oblivion/publish"
                self.assertEqual([f"{base}/{step}" for step in ("start", "file", "file", "finish")],
                                 [request.args[0] for request in requests])
                self.assertEqual(requests[0].kwargs["json"]["engineVersion"], "297.0.0")
                self.assertEqual(
                    [request.kwargs["headers"]["Robust-Cdn-Publish-File"] for request in requests[1:3]],
                    ["SS14.Client.zip", "SS14.Server_linux-x64.zip"],
                )
                self.assertTrue(all(not request.kwargs["allow_redirects"] for request in requests))

    def test_recusa_destino_inseguro_antes_da_requisicao(self):
        for url in ("", "https://cdn.goobstation.com/", "http://cdn.example.invalid/"):
            with self.subTest(url=url):
                environment = {**self.configuration, "PUBLISH_CDN_URL": url}
                with patch.dict(os.environ, environment, clear=True), \
                        patch.object(publisher.requests.Session, "post") as post:
                    with self.assertRaises(ValueError):
                        publisher.main()
                    post.assert_not_called()

    def test_recusa_cdn_legado_mesmo_codificado(self):
        # o requests decodifica o host antes de enviar o token
        for url in ("https://%63dn.goobstation.com/", "https://cdn%2egoobstation.com/",
                    "https://CDN.goobstation.com./"):
            with self.subTest(url=url):
                environment = {**self.configuration, "PUBLISH_CDN_URL": url}
                with patch.dict(os.environ, environment, clear=True):
                    with self.assertRaisesRegex(ValueError, "PUBLISH_CDN_URL"):
                        publisher.get_publish_endpoint()

    def test_redirecionamento_interrompe_publicacao(self):
        with tempfile.TemporaryDirectory() as directory:
            release = Path(directory)
            (release / "SS14.Client.zip").touch()
            (release / "SS14.Server_linux-x64.zip").touch()
            with patch.dict(os.environ, self.configuration, clear=True), \
                    patch.object(publisher, "RELEASE_DIR", release), \
                    patch.object(publisher.requests.Session, "post") as post:
                post.return_value.status_code = 302
                with self.assertRaisesRegex(RuntimeError, "302"):
                    publisher.main()
                self.assertEqual(post.call_count, 1)


if __name__ == "__main__":
    unittest.main()

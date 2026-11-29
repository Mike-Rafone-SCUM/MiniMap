"""Run every relay test with disposable, local-only TLS credentials.

Requires Python's cryptography package. No key or certificate is retained.
"""

import datetime
import os
import pathlib
import shutil
import subprocess
import tempfile

from cryptography import x509
from cryptography.hazmat.primitives import hashes, serialization
from cryptography.hazmat.primitives.asymmetric import rsa
from cryptography.x509.oid import NameOID


def main() -> int:
    relay = pathlib.Path(__file__).resolve().parents[1] / "relay"
    npm = shutil.which("npm")
    if npm is None:
        raise RuntimeError("npm is required to run relay tests")

    with tempfile.TemporaryDirectory(prefix="minimap-relay-test-") as temporary:
        key_path = pathlib.Path(temporary) / "key.pem"
        cert_path = pathlib.Path(temporary) / "cert.pem"
        key = rsa.generate_private_key(public_exponent=65537, key_size=2048)
        name = x509.Name([x509.NameAttribute(NameOID.COMMON_NAME, "localhost")])
        now = datetime.datetime.now(datetime.timezone.utc)
        certificate = (
            x509.CertificateBuilder()
            .subject_name(name)
            .issuer_name(name)
            .public_key(key.public_key())
            .serial_number(x509.random_serial_number())
            .not_valid_before(now - datetime.timedelta(minutes=1))
            .not_valid_after(now + datetime.timedelta(days=1))
            .add_extension(
                x509.SubjectAlternativeName([x509.DNSName("localhost")]),
                critical=False,
            )
            .sign(key, hashes.SHA256())
        )
        key_path.write_bytes(
            key.private_bytes(
                serialization.Encoding.PEM,
                serialization.PrivateFormat.TraditionalOpenSSL,
                serialization.NoEncryption(),
            )
        )
        cert_path.write_bytes(certificate.public_bytes(serialization.Encoding.PEM))
        environment = os.environ.copy()
        environment.update(TEST_KEY=str(key_path), TEST_CERT=str(cert_path))
        return subprocess.run([npm, "test"], cwd=relay, env=environment, check=False).returncode


if __name__ == "__main__":
    raise SystemExit(main())

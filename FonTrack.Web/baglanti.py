"""Yerel MySQL bağlantısını sadece bu projenin .NET User Secrets deposuna kaydeder."""
import getpass
import json
from pathlib import Path
import subprocess

def quote(value):
    return '"' + value.replace('"', '""') + '"'

if __name__ == "__main__":
    user = input("MySQL kullanıcı adı [root]: ").strip() or "root"
    port = int(input("MySQL portu [3306]: ").strip() or "3306")
    if not 0 < port < 65536:
        raise SystemExit("Geçersiz port.")
    password = getpass.getpass("MySQL parolası: ")
    if not password:
        raise SystemExit("Boş parola kaydedilmedi.")
    connection = (f"Server=127.0.0.1;Port={port};Database=fontrack;"
                  f"User={quote(user)};Password={quote(password)};")
    subprocess.run(["dotnet", "user-secrets", "set"],
                   cwd=Path(__file__).resolve().parent, check=True, text=True,
                   input=json.dumps({"ConnectionStrings:DefaultConnection": connection}))
    print("Bağlantı ayarı kaydedildi. Uygulamayı HTTPS profili ile çalıştırın.")

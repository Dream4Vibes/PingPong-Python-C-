from fastapi import FastAPI

app = FastAPI()

@app.get("/ping")
def ping():
    return "pong"

    # uvicorn PingPongServer:app --reload команда для запуска сервера
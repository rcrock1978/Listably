import json
import logging
import os
from datetime import datetime, timezone
from logging.handlers import TimedRotatingFileHandler
from typing import Any


class JSONFormatter(logging.Formatter):
    def format(self, record: logging.LogRecord) -> str:
        log_entry: dict[str, Any] = {
            "timestamp": datetime.fromtimestamp(record.created, tz=timezone.utc).isoformat().replace("+00:00", "Z"),
            "level": record.levelname,
            "logger": record.name,
            "module": record.module,
            "function": record.funcName,
            "line": record.lineno,
            "message": record.getMessage(),
        }
        if record.exc_info and record.exc_info[0]:
            log_entry["exception"] = self.formatException(record.exc_info)
        if hasattr(record, "entity"):
            log_entry["entity"] = record.entity
        if hasattr(record, "operation"):
            log_entry["operation"] = record.operation
        if hasattr(record, "listing_id"):
            log_entry["listing_id"] = record.listing_id
        if hasattr(record, "description_id"):
            log_entry["description_id"] = record.description_id
        if hasattr(record, "duration_ms"):
            log_entry["duration_ms"] = record.duration_ms
        if hasattr(record, "status"):
            log_entry["status"] = record.status
        if hasattr(record, "provider"):
            log_entry["provider"] = record.provider
        return json.dumps(log_entry, default=str)


class CRUDCreateRoutingHandler(logging.Handler):
    def __init__(self, log_dir: str = "logs/ai/crud", when: str = "midnight", backup_count: int = 90):
        super().__init__()
        self.log_dir = log_dir
        self.when = when
        self.backup_count = backup_count
        self._handlers: dict[str, TimedRotatingFileHandler] = {}
        os.makedirs(self.log_dir, exist_ok=True)

    def emit(self, record: logging.LogRecord) -> None:
        if getattr(record, "operation", None) != "CREATE":
            return
        entity = getattr(record, "entity", "unknown")
        if entity not in self._handlers:
            path = os.path.join(self.log_dir, f"create-{entity.lower()}.log")
            handler = TimedRotatingFileHandler(path, when=self.when, backupCount=self.backup_count, utc=True)
            handler.setFormatter(JSONFormatter())
            handler.setLevel(logging.DEBUG)
            self._handlers[entity] = handler
        self._handlers[entity].emit(record)

    def close(self) -> None:
        for h in self._handlers.values():
            h.close()
        super().close()


def configure_logging(
    log_dir: str = "logs/ai",
    level: int = logging.DEBUG,
    console: bool = True,
    json_file: bool = True,
    crud_routing: bool = True,
):
    os.makedirs(log_dir, exist_ok=True)

    root = logging.getLogger()
    root.setLevel(level)

    # Remove any existing handlers
    for h in root.handlers[:]:
        root.removeHandler(h)

    json_fmt = JSONFormatter()

    # Console handler (dev-friendly, still JSON)
    if console:
        console_handler = logging.StreamHandler()
        console_handler.setFormatter(json_fmt)
        console_handler.setLevel(level)
        root.addHandler(console_handler)

    # Daily rotating JSON file for all logs
    if json_file:
        main_path = os.path.join(log_dir, "listably-ai.log")
        file_handler = TimedRotatingFileHandler(main_path, when="midnight", backupCount=90, utc=True)
        file_handler.setFormatter(json_fmt)
        file_handler.setLevel(level)
        root.addHandler(file_handler)

    # CRUD create routing handler
    if crud_routing:
        crud_handler = CRUDCreateRoutingHandler(log_dir=os.path.join(log_dir, "crud"))
        crud_handler.setLevel(logging.DEBUG)
        root.addHandler(crud_handler)


def get_logger(name: str) -> logging.Logger:
    return logging.getLogger(f"listably.{name}")

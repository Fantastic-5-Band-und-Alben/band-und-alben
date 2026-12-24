import request from "supertest";
import { describe, expect, it } from "vitest";
import { createApp } from "../src/app.js";

describe("GET /health", () => {
  /**
   * Prüft, dass das Projektgerüst als HTTP-Anwendung gestartet werden kann.
   * Erwartet wird Status 200 mit dem Bereitschaftsstatus des Services.
   */
  it("meldet den Service als bereit", async () => {
    const response = await request(createApp()).get("/health");

    expect(response.status).toBe(200);
    expect(response.body).toEqual({ status: "ok" });
  });
});

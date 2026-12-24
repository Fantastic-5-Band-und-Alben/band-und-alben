import type { AlbumsRepository } from "../repository/albums-repository.js";
import type { BandServiceClient } from "../repository/band-service-client.js";

/** Die Fachlogik für POST /albums wird in #17 und #80 ergänzt. */
export class AlbumsService {
  constructor(
    private readonly albumsRepository: AlbumsRepository,
    private readonly bandServiceClient: BandServiceClient
  ) {}
}

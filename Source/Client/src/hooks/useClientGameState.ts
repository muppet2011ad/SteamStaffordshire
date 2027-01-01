import { z } from "zod";

import { useCallApi } from "./useCallApi";

const buildingTypeSchema = z.enum([
  "BoxFactory",
  "TextileMill",
  "Brewery",
  "Pottery",
  "IronWorks",
  "CoalMine",
]);

const privatePlayerSchema = z.object({
  hand: z.array(z.string()),
});

const publicPlayerSchema = z.object({
  money: z.int(),
  spent: z.int(),
  builtOrDeveloped: z.record(buildingTypeSchema, z.int()),
});

const buildingSchema = z.object({
  type: buildingTypeSchema,
  level: z.int(),
  resourceCount: z.int(),
  flipped: z.boolean(),
  owner: z.int(),
});

const citySchema = z.object({
  buildings: z.array(buildingSchema.nullable()),
});

const eraSchema = z.enum(["Canal", "Rail"]);

const globalMarketSchema = z.object({
  coalCount: z.int(),
  ironCount: z.int(),
});

const linkSchema = z.object({
  owner: z.int(),
  locations: z.array(z.string()),
});

const merchantTypeSchema = z.enum(["Any", "Pottery", "Mill"]);

const merchantSchema = z.object({
  type: merchantTypeSchema,
  hasBeer: z.boolean(),
});

const marketSchema = z.object({
  merchants: z.array(merchantSchema.nullable()),
});

const clientGameStateSchema = z.object({
  deckSize: z.int(),
  gameState: z.object({
    era: eraSchema,
    markets: z.record(z.string(), marketSchema),
    cities: z.record(z.string(), citySchema),
    links: z.array(linkSchema),
    globalMarket: globalMarketSchema,
    playerInfo: z.array(publicPlayerSchema),
    turnOrder: z.array(z.int()),
    turn: z.int(),
    activePlayer: z.int(),
    currentAction: z.int(),
  }),
  privatePlayerInfo: privatePlayerSchema,
});

type ClientGameState = z.output<typeof clientGameStateSchema>;

const useClientGameState = (gameId: string, player: number) => {
  const { callApi } = useCallApi();

  return {
    getClientGameState: async () =>
      await callApi("GET", `v1/gameState/${gameId}/${player}`, {
        responseType: clientGameStateSchema,
      }),
  };
};

export { useClientGameState };

export type { ClientGameState };

import { Application, extend, useApplication } from "@pixi/react";
import { ButtonContainer } from "@pixi/ui";
import { Container, Graphics, Rectangle, Sprite, Text } from "pixi.js";
import { useLayoutEffect, useRef } from "react";

import { useClientGameState } from "./hooks/useClientGameState";

// extend tells @pixi/react which PixiJS classes it can render as <pixi* /> elements
extend({ Sprite, Text, ButtonContainer, Container, Graphics });

const TitleText = () => {
  const { app } = useApplication();

  return (
    <pixiText
      anchor={0.5}
      text={"Steam: Staffordshire"}
      style={{ fontFamily: "Computer Modern", fontSize: 32, fill: "#eeeeee" }}
      position={{ x: app.screen.width / 2, y: app.screen.height / 2 }}
    />
  );
};

const StateButton = () => {
  const { app } = useApplication();
  const containerRef = useRef<Container>(null);

  useLayoutEffect(() => {
    const container = containerRef.current;

    if (!container) return;

    const bounds = container.getLocalBounds();

    container.pivot.set(
      bounds.x + bounds.width * 0.5,
      bounds.y + bounds.height * 0.5,
    );
  }, []);

  const { getClientGameState } = useClientGameState(
    "00000000-0000-0000-0000-000000000000",
    0,
  );

  return (
    <pixiContainer
      ref={containerRef}
      position={{ x: app.screen.width / 2, y: (4 * app.screen.height) / 7 }}
      eventMode="static"
      cursor="pointer"
      onClick={async () => console.log(await getClientGameState())}
      hitArea={new Rectangle(0, 0, 200, 60)}
    >
      <pixiGraphics
        draw={(graphics) => {
          graphics.roundRect(0, 0, 200, 60, 10).fill("darkgreen");
        }}
      />
      <pixiText
        text="Click me!"
        anchor={0.5}
        position={{ x: 100, y: 30 }}
        style={{ fontFamily: "Computer Modern", fontSize: 20, fill: "#eeeeee" }}
      />
    </pixiContainer>
  );
};

export default function App() {
  return (
    <Application background="#444444" resizeTo={window} antialias>
      <TitleText />
      <StateButton />
    </Application>
  );
}

import "@pixi/layout/react";
import "@pixi/layout";
import { LayoutContainer } from "@pixi/layout/components";
import { Application, extend, useApplication } from "@pixi/react";
import { Container, Graphics, Rectangle, Sprite, Text } from "pixi.js";
import { useEffect, useLayoutEffect, useRef } from "react";

import { useClientGameState } from "./hooks/useClientGameState";

// extend tells @pixi/react which PixiJS classes it can render as <pixi* /> elements
extend({ Sprite, Text, Container, Graphics, LayoutContainer });

const LayoutResizer: React.FC<{ children: React.ReactNode }> = ({
  children,
}) => {
  const layoutRef = useRef<Container>(null);
  const { app } = useApplication();

  useEffect(() => {
    const updateLayout = () => {
      if (layoutRef.current) {
        layoutRef.current.layout = {
          width: app.screen.width,
          height: app.screen.height,
        };
      }
    };

    // Set initial dimensions
    updateLayout();

    // Listen for subsequent resize events
    app.renderer.on("resize", updateLayout);

    return () => {
      app.renderer.off("resize", updateLayout);
    };
  }, [app]);

  return (
    <pixiContainer ref={layoutRef} layout={{}}>
      {children}
    </pixiContainer>
  );
};

const TitleText = () => {
  return (
    <pixiText
      anchor={0.5}
      text={"Steam: Staffordshire"}
      style={{
        fontFamily: "Computer Modern",
        fontSize: 32,
        fill: "#eeeeee",
      }}
      layout={{
        objectPosition: "center",
      }}
    />
  );
};

const StateButton = () => {
  const { getClientGameState } = useClientGameState(
    "00000000-0000-0000-0000-000000000000",
    0,
  );

  return (
    <pixiContainer
      eventMode="static"
      cursor="pointer"
      onClick={async () => console.log(await getClientGameState())}
      hitArea={new Rectangle(0, 0, 200, 60)}
      layout={{
        objectPosition: "center",
        width: 200,
        height: 60,
      }}
    >
      <pixiGraphics
        draw={(graphics) => {
          graphics
            .roundRect(0, 0, 200, 60, 10)
            .fill("darkgreen")
            .stroke("black");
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
      <LayoutResizer>
        <layoutContainer
          layout={{
            width: "100%",
            height: "100%",
            flexDirection: "column",
            justifyContent: "center",
            alignItems: "center",
            gap: 20,
          }}
        >
          <TitleText />
          <StateButton />
        </layoutContainer>
      </LayoutResizer>
    </Application>
  );
}

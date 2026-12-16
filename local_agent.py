import asyncio
import os
from google.antigravity import Agent, LocalOpenAIAgentConfig, policy


async def main():
  working_dir = os.path.dirname(os.path.abspath(__file__))

  config = LocalOpenAIAgentConfig(
      model="gemma4-agent",  # 기존 "gemma4:e4b"에서 변경
      base_url="http://localhost:11434/v1",
      workspaces=[working_dir],
      policies=[policy.allow_all()],
  ).lightweight()

  async with Agent(config) as agent:
    print("=== 로컬 Gemma 4 에이전트 시작 (종료: exit) ===")
    while True:
      prompt = input("\n명령 입력: ")
      if prompt.strip().lower() in ["exit", "quit"]:
        break
      response = await agent.chat(prompt)
      # 앞에 await 추가
      print("\n[Gemma 4 응답]\n", await response.text())


if __name__ == "__main__":
  asyncio.run(main())
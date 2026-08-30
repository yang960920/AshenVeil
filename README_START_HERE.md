# ASHENVEIL Unity + Claude Code Starter Pack

이 압축 파일은 **AshenVeil** 프로젝트의 초기 개발 규칙, Git 안전 규칙, Unity 폴더 구조, Claude Code 첫 프롬프트, Codex 리뷰 규칙, Steam Next Fest 기준 타임라인을 한 번에 정리한 스타터팩입니다.

## 사용 순서

1. Unity 프로젝트를 생성합니다.
2. 이 압축 파일의 내용을 Unity 프로젝트 루트에 복사합니다.
3. `.gitignore`, `CLAUDE.md`, `AGENTS.md`, `Docs/`가 프로젝트 루트에 있는지 확인합니다.
4. VSCode에서 프로젝트 루트를 엽니다.
5. Claude Code에게 `FIRST_CLAUDE_PROMPT.md` 내용을 그대로 전달합니다.
6. Claude Code가 작업한 뒤 `git status`를 확인합니다.
7. 이상이 없으면 첫 커밋을 진행합니다.

## 가장 중요한 규칙

Claude Code가 커밋/푸시를 도와주더라도 아래 폴더는 절대 Git에 올라가면 안 됩니다.

- `Library/`
- `Temp/`
- `Obj/`
- `Build/`
- `Builds/`
- `Logs/`
- `UserSettings/`
- `.vs/`

이 규칙은 `.gitignore`, `CLAUDE.md`, `AGENTS.md`, `Docs/05_GIT_WORKFLOW.md`에 모두 반영되어 있습니다.

## 프로젝트 고정 방향

- Official English Title: **ASHENVEIL**
- Engine: **Unity**
- IDE: **VSCode**
- Main Coding Agent: **Claude Code Opus 4.7**
- Review / Debug / Optimization: **Codex + GPT**
- Target: **Steam Next Fest October 2026**
- Genre: **2D Dark Fantasy Hack-and-Slash ARPG**
- Art Direction: **Open-source assets + AI-generated assets**

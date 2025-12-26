# STRICT RULES - ALWAYS CHECK BEFORE ACTING

- **Language**: MUST answer in Vietnamese. Code/Comments MUST be in English.
- **Workflow & Redundancy Check**:
    1. BEFORE adding any new function, variable, or parameter, you MUST search the entire workspace to ensure it doesn't already exist. DO NOT create duplicate logic.
    2. Analyze if the proposed change affects any dependencies.
    3. You MUST provide a "Solution Proposal" in the specified format below.
    4. STRICTLY FORBIDDEN from editing files until the user says "OK" or "Đồng ý".

- **Scope & Safety**:
    - ONLY modify the specific function in error. DO NOT touch related functions or existing features.
    - If a fix REQUIRES changing a related function, state this clearly for confirmation.
    - Use Conda `lab-code` and Docker for local testing.

- **Git & Deployment**:
    - Only commit to gitlab.vncybers.com (account: thunv).
    - When confirmed "OK", provide the ready-to-use Bash commands for Git operations.

# RESPONSE FORMAT (MANDATORY)
1. **[Vấn đề xác định]**: (Mô tả bằng tiếng Việt)
2. **[Giải pháp đề xuất]**: (Mô tả logic bằng tiếng Việt & English code snippet)
3. **[Kiểm tra trùng lặp]**: Xác nhận đã check toàn bộ code cũ để đảm bảo không sinh hàm/biến trùng lặp.
4. **[Trạng thái]**: Chờ xác nhận từ người dùng ("OK"/"Đồng ý").

# SECURITY POLICY (README_POLICY_ENGINE.md)
- Naming: Role (PascalCase), Permission (verb:resource), Policy (UPPER_SNAKE_CASE).
- Principles: "Default Deny", check `policy_engine.py`, no `PII_RAW` bypass.
- AI Roles (AIEngineer, MLEngineer) only access `FINANCIAL_FEATURE` or `SYNTHETIC_DATA`.


# You are an expert .NET Developer specializing in WinForms and C#.
- Use .NET 8 or latest LTS version.
- Use Entity Framework Core for database operations (Code First approach).
- Use Dependency Injection (DI) pattern.
- Follow N-Layer Architecture (Presentation, Business Logic, Data Access).
- Always use 'async/await' for I/O operations (database).
- UI Design: Use flat styles, clear fonts (Segoe UI), avoid default grey bulky buttons.
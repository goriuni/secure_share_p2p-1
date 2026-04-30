 [Update] SecureShare P2P 1.0 - 보안 및 파일 전송 기능 고도화

   요약 (Summary)
  단순 텍스트 기반의 1:1 TCP 채팅 프로그램에서 JSON 패킷 구조 기반의 AES-256
  암호화 통신 및 보안 파일 전송 시스템(SecureShare)으로 전면 개편되었습니다. UI
  레이아웃이 확장되었고 통신 프로토콜의 확장성과 안정성이 대폭 강화되었습니다.

  ---

   1. UI/UX 디자인 변경 사항 (Form1.Designer.cs)
  기존의 [IP 입력 + 접속/대기 + 로그창 + 입력창] 구조에서 새로운 보안 기능들을
  위한 컨트롤들이 대거 추가되고 레이아웃이 반응형으로 최적화되었습니다.

   * [추가] 닉네임 설정 (txtNickname, lblNickname): 상단 좌측에 사용자 식별을
     위한 닉네임 입력란 추가 (기본값: "User1").
   * [추가] 보안 키 설정 (txtKey, lblKey): 암호화/복호화에 사용될 AES-256 대칭키
     입력란 추가 (UseSystemPasswordChar = true 적용으로 마스킹 처리).
   * [추가] 수동 연결 종료 (btnDisconnect): 상단 우측에 통신을 안전하게 끊을 수
     있는 '종료' 버튼 추가 (연결 시에만 활성화).
   * [추가] 파일 선택 및 표시 (btnSelectFile, txtFileName): 상단 영역 바로 아래에
     전송할 파일을 고를 수 있는 버튼과 선택된 파일의 경로를 보여주는 읽기 전용
     텍스트박스 추가.
   * [개선] 반응형 레이아웃 (AnchorStyles): 폼 창 크기 조절 시 모든 요소(로그 창,
     메시지 입력 창, 파일 경로 창 등)가 깨지지 않고 자연스럽게 늘어나도록 Anchor
     속성 적용 완료.

  ---

  🛠️ 2. 핵심 통신 로직 변경 사항 (Form1.cs)

  🔹 2.1. JSON 기반 패킷 프로토콜 도입 (Protocol Refactoring)
   * 단순 문자열(string) 전송 방식에서 확장성을 위해 SecurePacket 클래스 기반의
     JSON 직렬화/역직렬화 방식으로 통신 프로토콜을 전면 교체했습니다.
     (System.Text.Json 사용)
   * 지원 패킷 타입(Type): 
       * TEXT (일반 메시지)
       * DISCONNECT (연결 종료 알림)
       * FILE_INFO (파일 전송 요청 메타데이터)
       * FILE_ACCEPT / FILE_REJECT (파일 수신 승인/거절)
       * FILE_DATA (실제 파일 바이너리 데이터)

  🔹 2.2. 강력한 AES-256 암호화 적용 (Security)
   * System.Security.Cryptography를 활용한 CryptoHelper 정적 클래스 신규 구현.
   * Rfc2898DeriveBytes를 통해 사용자가 입력한 비밀번호(보안 키)로부터 안전한
     256비트 키와 IV를 생성합니다.
   * 텍스트 암호화: 주고받는 모든 텍스트 메시지는 AES-256으로 암호화되어 전송되고
     수신 시 복호화됩니다. 키가 다를 경우 [복호화 실패] 경고를 출력합니다.
   * 바이너리 암호화: 파일 전송 시 파일의 Byte 배열을 직접 암호화하고 Base64로
     인코딩하여 전송하는 로직(EncryptBytes, DecryptBytes)을 추가했습니다.

  🔹 2.3. P2P 보안 파일 전송 시스템 (File Transfer Workflow)
   * 파일 전송 승인/거절 프로세스: 파일을 선택하면 즉시 전송하지 않고 상대방에게
     메타데이터(FILE_INFO)를 먼저 보냅니다. 상대방은 MessageBox 팝업을 통해 수락
     여부를 결정할 수 있습니다.
   * 안전한 파일 저장: 수신자가 수락(FILE_ACCEPT)하면 암호화된 데이터가 전송되며,
     복호화 성공 시 수신자의 바탕화면(Desktop)에 Received_파일명 형태로 자동
     저장됩니다.

  🔹 2.4. 안정성 및 사용자 편의성 개선 (Stability & UX)
   * 안전한 종료 핸드쉐이크: btnDisconnect 클릭 시 상대방에게 DISCONNECT 패킷을
     전송하여 상대방 프로그램도 정상적으로 통신 루프를 탈출하고 자원을 정리하도록
     개선했습니다.
   * Enter 키 전송 최적화: 메시지 입력창에서 Enter 키 입력 시 e.SuppressKeyPress
     = true를 적용하여 윈도우 시스템 경고음(띵 소리)을 제거했습니다.
   * Null 체크 방어 코드: SendPacket 공통 비동기 메서드를 구현하여 _writer의 Null
     Reference Exception(CS8602 경고)을 원천 차단했습니다.
